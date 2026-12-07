using Inkfy.Domain.Enums;

namespace Inkfy.Application.DTOs.Chat;

public sealed record IniciarConversaRequest(Guid TatuadorId);

public sealed record EnviarMensagemRequest(
    TipoMensagem TipoMensagem,
    string? Conteudo,
    string? UrlAnexo,
    decimal? ValorTotalProposta,
    DateTime? DataSugerida,
    int? DuracaoMinutos);

public sealed record ConversaResponse(
    Guid Id,
    Guid ClienteId,
    string ClienteNome,
    Guid TatuadorId,
    string TatuadorNomeArtistico,
    DateTime CriadoEm,
    DateTime AtualizadoEm);

public sealed record MensagemResponse(
    Guid Id,
    Guid ConversaId,
    Guid RemetenteId,
    TipoMensagem TipoMensagem,
    string? Conteudo,
    string? UrlAnexo,
    decimal? ValorTotalProposta,
    decimal? ValorSinalProposta,
    DateTime? DataSugerida,
    int? DuracaoMinutos,
    bool Lida,
    DateTime EnviadaEm);
