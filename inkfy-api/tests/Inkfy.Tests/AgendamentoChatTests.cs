using Inkfy.Application.DTOs.Agendamentos;
using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Inkfy.Application.Services;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Xunit;

namespace Inkfy.Tests;

public sealed class AgendamentoChatTests
{
    [Fact]
    public void PreReserva_DeveDefinirTravaDe15MinutosELimite48Horas()
    {
        var agora = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var inicioSessao = new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc);

        var agendamento = Agendamento.CriarPreReserva(
            clienteId: Guid.NewGuid(),
            tatuadorId: Guid.NewGuid(),
            dataHoraInicio: inicioSessao,
            dataHoraFim: inicioSessao.AddHours(2),
            valorTotal: 800m,
            valorSinal: 240m,
            prazoCancelamentoHoras: 48,
            agoraUtc: agora);

        Assert.Equal(StatusAgendamento.PRE_RESERVA, agendamento.Status);
        Assert.Equal(agora.AddMinutes(15), agendamento.ExpiraEm);
        Assert.Equal(inicioSessao.AddHours(-48), agendamento.DataLimiteCancelamento);
    }

    [Fact]
    public void ConfirmarPagamento_Apos15MinutosExpirados_DeveLancarExcecao()
    {
        var agora = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var inicioSessao = agora.AddDays(5);

        var agendamento = Agendamento.CriarPreReserva(
            Guid.NewGuid(), Guid.NewGuid(), inicioSessao, inicioSessao.AddHours(2), 500m, 150m, 48, agoraUtc: agora);

        var depoisDe16Min = agora.AddMinutes(16);

        Assert.Throws<RegraDeNegocioException>(() => agendamento.ConfirmarPagamento(depoisDe16Min));
    }

    [Fact]
    public void Cancelar_ComAntecedenciaMaiorOuIgual48h_DeveReembolsar100Porcento()
    {
        var agora = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var inicioSessao = new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc);

        var agendamento = Agendamento.CriarPreReserva(
            Guid.NewGuid(), Guid.NewGuid(), inicioSessao, inicioSessao.AddHours(2), 600m, 180m, 48, agoraUtc: agora);
        agendamento.ConfirmarPagamento(agora.AddMinutes(3));

        // 50 horas antes da sessão (>= 48h)
        var deveEstornar = agendamento.Cancelar(inicioSessao.AddHours(-50));

        Assert.True(deveEstornar);
        Assert.Equal(StatusAgendamento.CANCELADO_REEMBOLSADO, agendamento.Status);
    }

    [Fact]
    public void Cancelar_ComAntecedenciaMenorQue48h_DeveReterSinal()
    {
        var agora = new DateTime(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);
        var inicioSessao = new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc);

        var agendamento = Agendamento.CriarPreReserva(
            Guid.NewGuid(), Guid.NewGuid(), inicioSessao, inicioSessao.AddHours(2), 600m, 180m, 48, agoraUtc: agora);
        agendamento.ConfirmarPagamento(agora.AddMinutes(3));

        // 12 horas antes da sessão (< 48h)
        var deveEstornar = agendamento.Cancelar(inicioSessao.AddHours(-12));

        Assert.False(deveEstornar);
        Assert.Equal(StatusAgendamento.CANCELADO_RETIDO, agendamento.Status);
    }

    [Fact]
    public async Task AgendamentoService_NoShow_DeveReterTransacaoECreditarReceitaNoLivroCaixa()
    {
        var usuarioTatuadorId = Guid.NewGuid();
        var clienteId = Guid.NewGuid();
        var tatuador = PerfilTatuador.Criar(usuarioTatuadorId, "Marina Ink", "BH", -19.93m, -43.93m, tipoSinal: TipoSinal.PERCENTUAL, valorSinal: 30m);

        var agendamentoRepo = new InMemoryAgendamentoRepo();
        var service = new AgendamentoService(
            new SingleTatuadorRepo(tatuador),
            new EmptyPortfolioRepo(),
            agendamentoRepo,
            new FakeGateway());

        var criado = await service.CriarPreReservaAsync(clienteId, new CriarPreReservaRequest(
            TatuadorId: tatuador.Id,
            FlashId: null,
            DataHoraInicio: DateTime.UtcNow.AddDays(3),
            DataHoraFim: DateTime.UtcNow.AddDays(3).AddHours(2),
            ValorTotal: 1000m));

        await service.ProcessarWebhookPagamentoAsync(new WebhookPagamentoRequest(criado.Pagamento!.GatewayTxId!, "PAGO"));

        var noShow = await service.MarcarNoShowAsync(usuarioTatuadorId, criado.Id);

        Assert.Equal(StatusAgendamento.NO_SHOW, noShow.Status);
        Assert.Equal(StatusPagamento.RETIDO, noShow.Pagamento!.Status);
        Assert.Single(agendamentoRepo.Lancamentos);
        Assert.Equal(TipoLancamentoFinanceiro.RECEITA, agendamentoRepo.Lancamentos[0].Tipo);
        Assert.Equal(300m, agendamentoRepo.Lancamentos[0].Valor);
    }

    [Fact]
    public async Task AgendamentoService_Concluir_DeveCreditarReceitaTotalNoDre()
    {
        var usuarioTatuadorId = Guid.NewGuid();
        var clienteId = Guid.NewGuid();
        var tatuador = PerfilTatuador.Criar(usuarioTatuadorId, "Marina Ink", "BH", -19.93m, -43.93m, tipoSinal: TipoSinal.FIXO, valorSinal: 100m);

        var agendamentoRepo = new InMemoryAgendamentoRepo();
        var service = new AgendamentoService(
            new SingleTatuadorRepo(tatuador),
            new EmptyPortfolioRepo(),
            agendamentoRepo,
            new FakeGateway());

        var criado = await service.CriarPreReservaAsync(clienteId, new CriarPreReservaRequest(
            tatuador.Id, null, DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(5).AddHours(2), 750m));

        await service.ProcessarWebhookPagamentoAsync(new WebhookPagamentoRequest(criado.Pagamento!.GatewayTxId!, "PAGO"));
        var concluido = await service.ConcluirAsync(usuarioTatuadorId, criado.Id);

        Assert.Equal(StatusAgendamento.CONCLUIDO, concluido.Status);
        Assert.Single(agendamentoRepo.Lancamentos);
        Assert.Equal(750m, agendamentoRepo.Lancamentos[0].Valor);
    }

    private sealed class FakeGateway : IGatewayPagamento
    {
        public Task<CobrancaGatewayResult> GerarCobrancaAsync(Guid agendamentoId, decimal valor, MetodoPagamento metodo, string? chavePixDestino, CancellationToken ct = default) =>
            Task.FromResult(new CobrancaGatewayResult($"tx_{agendamentoId:N}", "PIX_QR_CODE"));
        public Task EstornarAsync(string gatewayTxId, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class SingleTatuadorRepo : ITatuadorRepository
    {
        private readonly PerfilTatuador _perfil;
        public SingleTatuadorRepo(PerfilTatuador perfil) => _perfil = perfil;
        public Task<PerfilTatuador?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_perfil.Id == id ? _perfil : null);
        public Task<PerfilTatuador?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken ct = default) => Task.FromResult(_perfil.UsuarioId == usuarioId ? _perfil : null);
        public Task SalvarPerfilComEstilosAsync(PerfilTatuador perfil, bool ehNovo, IReadOnlyCollection<Guid> estiloIds, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(ExplorarTatuadoresQuery query, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<TatuadorExplorarResponse>>(Array.Empty<TatuadorExplorarResponse>());
    }

    private sealed class EmptyPortfolioRepo : IPortfolioRepository
    {
        public Task<IReadOnlyList<ItemPortfolio>> ListarPorTatuadorIdAsync(Guid tatuadorId, bool? apenasCicatrizadas = null, bool? apenasFlashes = null, Guid? estiloId = null, CancellationToken ct = default) => Task.FromResult<IReadOnlyList<ItemPortfolio>>(Array.Empty<ItemPortfolio>());
        public Task<ItemPortfolio?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<ItemPortfolio?>(null);
        public Task AdicionarAsync(ItemPortfolio item, CancellationToken ct = default) => Task.CompletedTask;
        public Task RemoverAsync(ItemPortfolio item, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class InMemoryAgendamentoRepo : IAgendamentoRepository
    {
        private readonly List<(Agendamento A, TransacaoPagamento T)> _store = new();
        public List<LancamentoFinanceiro> Lancamentos { get; } = new();

        public Task CriarPreReservaAtomicaAsync(Agendamento agendamento, TransacaoPagamento transacao, Guid? flashIdParaReservar, CancellationToken ct = default)
        {
            _store.Add((agendamento, transacao));
            return Task.CompletedTask;
        }

        public Task<(Agendamento Agendamento, TransacaoPagamento? Transacao)?> ObterComPagamentoPorIdAsync(Guid agendamentoId, CancellationToken ct = default)
        {
            var found = _store.FirstOrDefault(x => x.A.Id == agendamentoId);
            return Task.FromResult<(Agendamento, TransacaoPagamento?)?>(found.A is null ? null : (found.A, found.T));
        }

        public Task<(Agendamento Agendamento, TransacaoPagamento Transacao)?> ObterPorGatewayTxIdAsync(string gatewayTxId, CancellationToken ct = default)
        {
            var found = _store.FirstOrDefault(x => x.T.GatewayTxId == gatewayTxId);
            return Task.FromResult<(Agendamento, TransacaoPagamento)?>(found.A is null ? null : (found.A, found.T));
        }

        public Task<IReadOnlyList<(Agendamento Agendamento, TransacaoPagamento? Transacao)>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<(Agendamento, TransacaoPagamento?)>>(_store.Select(x => (x.A, (TransacaoPagamento?)x.T)).ToList());

        public Task SalvarAlteracoesComLancamentoAsync(Agendamento agendamento, TransacaoPagamento? transacao, LancamentoFinanceiro? lancamentoFinanceiro, bool liberarFlash, CancellationToken ct = default)
        {
            if (lancamentoFinanceiro is not null) Lancamentos.Add(lancamentoFinanceiro);
            return Task.CompletedTask;
        }
    }
}
