using Inkfy.Domain.Enums;

namespace Inkfy.Application.DTOs.Auth;

public sealed record RegistrarUsuarioRequest(
    string Nome,
    string Email,
    string Senha,
    DateOnly DataNascimento,
    TipoUsuario TipoUsuario,
    bool AceiteLgpd);

public sealed record LoginRequest(
    string Email,
    string Senha);

public sealed record UsuarioResponse(
    Guid Id,
    string Nome,
    string Email,
    DateOnly DataNascimento,
    TipoUsuario TipoUsuario,
    bool AceiteLgpd,
    DateTime CriadoEm);

public sealed record AuthResponse(
    string Token,
    DateTime ExpiraEm,
    UsuarioResponse Usuario);

public sealed record EstiloResponse(
    Guid Id,
    string Nome);
