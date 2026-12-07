using Inkfy.Application.DTOs.Auth;
using Inkfy.Domain.Enums;

namespace Inkfy.Application.DTOs.Tatuadores;

public sealed record CriarAtualizarPerfilTatuadorRequest(
    string NomeArtistico,
    string? Bio,
    string? NomeEstudio,
    string EnderecoCompleto,
    decimal Latitude,
    decimal Longitude,
    TipoSinal TipoSinal,
    decimal ValorSinal,
    int PrazoCancelamentoHoras,
    string? ChavePix,
    IReadOnlyList<Guid> EstiloIds);

public sealed record PerfilTatuadorResponse(
    Guid Id,
    Guid UsuarioId,
    string NomeArtistico,
    string? Bio,
    string? NomeEstudio,
    string EnderecoCompleto,
    decimal Latitude,
    decimal Longitude,
    TipoSinal TipoSinal,
    decimal ValorSinal,
    int PrazoCancelamentoHoras,
    string? ChavePix,
    decimal NotaMedia,
    int TotalAvaliacoes,
    IReadOnlyList<EstiloResponse> Estilos);

public sealed record CriarDisponibilidadeRequest(
    byte? DiaSemana,
    DateOnly? DataEspecifica,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    bool Bloqueado,
    string? Motivo);

public sealed record DisponibilidadeResponse(
    Guid Id,
    Guid TatuadorId,
    byte? DiaSemana,
    DateOnly? DataEspecifica,
    TimeOnly HoraInicio,
    TimeOnly HoraFim,
    bool Bloqueado,
    string? Motivo);
