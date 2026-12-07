using Inkfy.Application.DTOs.Agendamentos;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Application.Services;

public sealed class AgendamentoService : IAgendamentoService
{
    private readonly ITatuadorRepository _tatuadorRepository;
    private readonly IPortfolioRepository _portfolioRepository;
    private readonly IAgendamentoRepository _agendamentoRepository;
    private readonly IGatewayPagamento _gatewayPagamento;

    public AgendamentoService(
        ITatuadorRepository tatuadorRepository,
        IPortfolioRepository portfolioRepository,
        IAgendamentoRepository agendamentoRepository,
        IGatewayPagamento gatewayPagamento)
    {
        _tatuadorRepository = tatuadorRepository;
        _portfolioRepository = portfolioRepository;
        _agendamentoRepository = agendamentoRepository;
        _gatewayPagamento = gatewayPagamento;
    }

    public async Task<AgendamentoResponse> CriarPreReservaAsync(
        Guid clienteId,
        CriarPreReservaRequest request,
        CancellationToken cancellationToken = default)
    {
        var tatuador = await _tatuadorRepository.ObterPorIdAsync(request.TatuadorId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Tatuador não encontrado.");

        if (tatuador.UsuarioId == clienteId)
            throw new RegraDeNegocioException("Você não pode agendar uma sessão consigo mesmo.");

        decimal valorTotal;
        if (request.FlashId.HasValue)
        {
            var flash = await _portfolioRepository.ObterPorIdAsync(request.FlashId.Value, cancellationToken)
                ?? throw new RecursoNaoEncontradoException("Desenho Flash não encontrado.");

            if (flash.TatuadorId != tatuador.Id || !flash.EhFlash)
                throw new RegraDeNegocioException("O item informado não é um Flash válido deste tatuador.");

            if (!flash.DisponivelReserva)
                throw new ConflitoException("Este Flash já está reservado ou indisponível.");

            valorTotal = flash.PrecoFlash
                ?? throw new RegraDeNegocioException("O Flash selecionado não possui preço configurado.");
        }
        else
        {
            if (!request.ValorTotal.HasValue || request.ValorTotal.Value <= 0)
                throw new RegraDeNegocioException("Informe o valor total da sessão para criar a pré-reserva.");

            valorTotal = request.ValorTotal.Value;
        }

        var valorSinal = tatuador.CalcularValorSinal(valorTotal);

        var agendamento = Agendamento.CriarPreReserva(
            clienteId: clienteId,
            tatuadorId: tatuador.Id,
            dataHoraInicio: request.DataHoraInicio,
            dataHoraFim: request.DataHoraFim,
            valorTotal: valorTotal,
            valorSinal: valorSinal,
            prazoCancelamentoHoras: tatuador.PrazoCancelamentoHoras,
            flashId: request.FlashId,
            observacoes: request.Observacoes);

        var cobranca = await _gatewayPagamento.GerarCobrancaAsync(
            agendamento.Id,
            valorSinal,
            request.MetodoPagamento,
            tatuador.ChavePix,
            cancellationToken);

        var transacao = TransacaoPagamento.CriarPendente(
            agendamentoId: agendamento.Id,
            valor: valorSinal,
            metodo: request.MetodoPagamento,
            gatewayTxId: cobranca.GatewayTxId,
            qrCodePix: cobranca.QrCodePix);

        await _agendamentoRepository.CriarPreReservaAtomicaAsync(
            agendamento,
            transacao,
            request.FlashId,
            cancellationToken);

        return Mapear(agendamento, transacao);
    }

    public async Task<IReadOnlyList<AgendamentoResponse>> ListarMeusAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var lista = await _agendamentoRepository.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        return lista.Select(x => Mapear(x.Agendamento, x.Transacao)).ToList();
    }

    public async Task<AgendamentoResponse> ProcessarWebhookPagamentoAsync(
        WebhookPagamentoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.GatewayTxId))
            throw new RegraDeNegocioException("O campo gatewayTxId é obrigatório.");

        var encontrado = await _agendamentoRepository.ObterPorGatewayTxIdAsync(request.GatewayTxId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Transação de pagamento não encontrada.");

        var (agendamento, transacao) = encontrado;

        if (!string.Equals(request.Status, "PAGO", StringComparison.OrdinalIgnoreCase))
            return Mapear(agendamento, transacao);

        // Idempotência: webhook repetido para transação já liquidada
        if (transacao.Status == StatusPagamento.PAGO && agendamento.Status == StatusAgendamento.CONFIRMADO)
            return Mapear(agendamento, transacao);

        agendamento.ConfirmarPagamento();
        transacao.MarcarComoPago();

        await _agendamentoRepository.SalvarAlteracoesComLancamentoAsync(
            agendamento,
            transacao,
            lancamentoFinanceiro: null,
            liberarFlash: false,
            cancellationToken);

        return Mapear(agendamento, transacao);
    }

    public async Task<AgendamentoResponse> CancelarAsync(
        Guid usuarioId,
        Guid agendamentoId,
        CancellationToken cancellationToken = default)
    {
        var encontrado = await _agendamentoRepository.ObterComPagamentoPorIdAsync(agendamentoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Agendamento não encontrado.");

        var (agendamento, transacao) = encontrado;
        var tatuador = await _tatuadorRepository.ObterPorIdAsync(agendamento.TatuadorId, cancellationToken);

        var ehParticipante = agendamento.ClienteId == usuarioId || tatuador?.UsuarioId == usuarioId;
        if (!ehParticipante)
            throw new NaoAutorizadoException("Você não tem permissão para cancelar este agendamento.");

        var estornarSinal = agendamento.Cancelar();
        LancamentoFinanceiro? lancamento = null;

        if (estornarSinal)
        {
            if (transacao is not null && transacao.Status == StatusPagamento.PAGO)
            {
                if (!string.IsNullOrWhiteSpace(transacao.GatewayTxId))
                    await _gatewayPagamento.EstornarAsync(transacao.GatewayTxId, cancellationToken);

                transacao.Estornar();
            }
        }
        else
        {
            if (transacao is not null && transacao.Status == StatusPagamento.PAGO)
            {
                transacao.Reter();
                lancamento = LancamentoFinanceiro.Criar(
                    tatuadorId: agendamento.TatuadorId,
                    tipo: TipoLancamentoFinanceiro.RECEITA,
                    categoria: "Sinal Retido (Cancelamento < 48h)",
                    valor: agendamento.ValorSinal,
                    dataCompetencia: DateOnly.FromDateTime(DateTime.UtcNow),
                    descricao: $"Retenção de sinal do agendamento {agendamento.Id}",
                    agendamentoId: agendamento.Id);
            }
        }

        await _agendamentoRepository.SalvarAlteracoesComLancamentoAsync(
            agendamento,
            transacao,
            lancamento,
            liberarFlash: agendamento.FlashId.HasValue,
            cancellationToken);

        return Mapear(agendamento, transacao);
    }

    public async Task<AgendamentoResponse> MarcarNoShowAsync(
        Guid usuarioId,
        Guid agendamentoId,
        CancellationToken cancellationToken = default)
    {
        var encontrado = await _agendamentoRepository.ObterComPagamentoPorIdAsync(agendamentoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Agendamento não encontrado.");

        var (agendamento, transacao) = encontrado;
        var tatuador = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Apenas o tatuador responsável pode marcar NO_SHOW.");

        if (agendamento.TatuadorId != tatuador.Id)
            throw new NaoAutorizadoException("Você não é o tatuador responsável por este agendamento.");

        agendamento.MarcarNoShow();

        LancamentoFinanceiro? lancamento = null;
        if (transacao is not null && transacao.Status == StatusPagamento.PAGO)
        {
            transacao.Reter();
            lancamento = LancamentoFinanceiro.Criar(
                tatuadorId: agendamento.TatuadorId,
                tipo: TipoLancamentoFinanceiro.RECEITA,
                categoria: "Sinal Retido (No-Show)",
                valor: agendamento.ValorSinal,
                dataCompetencia: DateOnly.FromDateTime(DateTime.UtcNow),
                descricao: $"Retenção de sinal por falta (No-Show) no agendamento {agendamento.Id}",
                agendamentoId: agendamento.Id);
        }

        await _agendamentoRepository.SalvarAlteracoesComLancamentoAsync(
            agendamento,
            transacao,
            lancamento,
            liberarFlash: agendamento.FlashId.HasValue,
            cancellationToken);

        return Mapear(agendamento, transacao);
    }

    public async Task<AgendamentoResponse> ConcluirAsync(
        Guid usuarioId,
        Guid agendamentoId,
        CancellationToken cancellationToken = default)
    {
        var encontrado = await _agendamentoRepository.ObterComPagamentoPorIdAsync(agendamentoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Agendamento não encontrado.");

        var (agendamento, transacao) = encontrado;
        var tatuador = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Apenas o tatuador responsável pode concluir a sessão.");

        if (agendamento.TatuadorId != tatuador.Id)
            throw new NaoAutorizadoException("Você não é o tatuador responsável por este agendamento.");

        agendamento.Concluir();

        var lancamento = LancamentoFinanceiro.Criar(
            tatuadorId: agendamento.TatuadorId,
            tipo: TipoLancamentoFinanceiro.RECEITA,
            categoria: "Sessão Concluída",
            valor: agendamento.ValorTotal,
            dataCompetencia: DateOnly.FromDateTime(DateTime.UtcNow),
            descricao: $"Liquidação da sessão do agendamento {agendamento.Id}",
            agendamentoId: agendamento.Id);

        await _agendamentoRepository.SalvarAlteracoesComLancamentoAsync(
            agendamento,
            transacao,
            lancamento,
            liberarFlash: false,
            cancellationToken);

        return Mapear(agendamento, transacao);
    }

    private static AgendamentoResponse Mapear(Agendamento a, TransacaoPagamento? t) =>
        new(
            a.Id,
            a.ClienteId,
            a.TatuadorId,
            a.FlashId,
            a.DataHoraInicio,
            a.DataHoraFim,
            a.ValorTotal,
            a.ValorSinal,
            a.Status,
            a.ExpiraEm,
            a.DataLimiteCancelamento,
            a.Observacoes,
            a.CriadoEm,
            t is null ? null : new TransacaoPagamentoResponse(t.Id, t.GatewayTxId, t.Metodo, t.Valor, t.Status, t.QrCodePix, t.PagoEm));
}
