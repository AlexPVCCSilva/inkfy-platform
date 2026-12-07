using Inkfy.Application.DTOs.Agendamentos;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;

namespace Inkfy.Application.Interfaces;

public sealed record CobrancaGatewayResult(string GatewayTxId, string QrCodePix);

public interface IGatewayPagamento
{
    Task<CobrancaGatewayResult> GerarCobrancaAsync(
        Guid agendamentoId,
        decimal valor,
        MetodoPagamento metodo,
        string? chavePixDestino,
        CancellationToken cancellationToken = default);

    Task EstornarAsync(string gatewayTxId, CancellationToken cancellationToken = default);
}

public interface IAgendamentoRepository
{
    Task CriarPreReservaAtomicaAsync(
        Agendamento agendamento,
        TransacaoPagamento transacao,
        Guid? flashIdParaReservar,
        CancellationToken cancellationToken = default);

    Task<(Agendamento Agendamento, TransacaoPagamento? Transacao)?> ObterComPagamentoPorIdAsync(
        Guid agendamentoId,
        CancellationToken cancellationToken = default);

    Task<(Agendamento Agendamento, TransacaoPagamento Transacao)?> ObterPorGatewayTxIdAsync(
        string gatewayTxId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<(Agendamento Agendamento, TransacaoPagamento? Transacao)>> ListarPorUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task SalvarAlteracoesComLancamentoAsync(
        Agendamento agendamento,
        TransacaoPagamento? transacao,
        LancamentoFinanceiro? lancamentoFinanceiro,
        bool liberarFlash,
        CancellationToken cancellationToken = default);
}

public interface IAgendamentoService
{
    Task<AgendamentoResponse> CriarPreReservaAsync(Guid clienteId, CriarPreReservaRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AgendamentoResponse>> ListarMeusAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<AgendamentoResponse> ProcessarWebhookPagamentoAsync(WebhookPagamentoRequest request, CancellationToken cancellationToken = default);
    Task<AgendamentoResponse> CancelarAsync(Guid usuarioId, Guid agendamentoId, CancellationToken cancellationToken = default);
    Task<AgendamentoResponse> MarcarNoShowAsync(Guid usuarioId, Guid agendamentoId, CancellationToken cancellationToken = default);
    Task<AgendamentoResponse> ConcluirAsync(Guid usuarioId, Guid agendamentoId, CancellationToken cancellationToken = default);
}
