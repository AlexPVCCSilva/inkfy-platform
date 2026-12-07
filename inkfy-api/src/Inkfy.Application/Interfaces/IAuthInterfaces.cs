using Inkfy.Application.DTOs.Auth;
using Inkfy.Domain.Entities;

namespace Inkfy.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default);
}

public interface IEstiloRepository
{
    Task<IReadOnlyList<Estilo>> ListarTodosAsync(CancellationToken cancellationToken = default);
}

public interface IPasswordHasher
{
    string Hash(string senha);
    bool Verificar(string senha, string senhaHash);
}

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario);
}

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UsuarioResponse> ObterUsuarioPorIdAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}
