using Inkfy.Domain.Enums;

namespace Inkfy.Application.DTOs.Agendamentos;

public sealed record CriarPreReservaRequest(
    Guid TatuadorId,
    Guid? FlashId,
    DateTime DataHoraInicio,
    DateTime DataHoraFim,
    decimal? ValorTotal,
    MetodoPagamento MetodoPagamento = MetodoPagamento.PIX,
    string? Observacoes = null);

public sealed record TransacaoPagamentoResponse(
    Guid Id,
    string? GatewayTxId,
    MetodoPagamento Metodo,
    decimal Valor,
    StatusPagamento Status,
    string? QrCodePix,
    DateTime? PagoEm);

public sealed record AgendamentoResponse(
    Guid Id,
    Guid ClienteId,
    Guid TatuadorId,
    Guid? FlashId,
    DateTime DataHoraInicio,
    DateTime DataHoraFim,
    decimal ValorTotal,
    decimal ValorSinal,
    StatusAgendamento Status,
    DateTime? ExpiraEm,
    DateTime DataLimiteCancelamento,
    string? Observacoes,
    DateTime CriadoEm,
    TransacaoPagamentoResponse? Pagamento);

public sealed record WebhookPagamentoRequest(
    string GatewayTxId,
    string Status);
