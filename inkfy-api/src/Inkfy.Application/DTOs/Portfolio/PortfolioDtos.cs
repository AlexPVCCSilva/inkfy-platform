namespace Inkfy.Application.DTOs.Portfolio;

public sealed record CriarItemPortfolioRequest(
    Guid EstiloId,
    string Titulo,
    string UrlImagem,
    bool Cicatrizada,
    bool EhFlash,
    decimal? PrecoFlash,
    decimal? TamanhoCm,
    bool? DisponivelReserva);

public sealed record ItemPortfolioResponse(
    Guid Id,
    Guid TatuadorId,
    Guid EstiloId,
    string EstiloNome,
    string Titulo,
    string UrlImagem,
    bool Cicatrizada,
    bool EhFlash,
    decimal? PrecoFlash,
    decimal? TamanhoCm,
    bool DisponivelReserva,
    DateTime CriadoEm);
