using Inkfy.Application.DTOs.Auth;
using Inkfy.Application.Interfaces;
using Inkfy.Application.Services;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Xunit;

namespace Inkfy.Tests;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task RegistrarELogin_FluxoCompleto_DeveRetornarTokenJwt()
    {
        var repo = new InMemoryUsuarioRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        var registro = await service.RegistrarAsync(new RegistrarUsuarioRequest(
            Nome: "Bernardo Mendes",
            Email: "bernardo@inkfy.dev",
            Senha: "SenhaForte123!",
            DataNascimento: new DateOnly(2000, 3, 10),
            TipoUsuario: TipoUsuario.TATUADOR,
            AceiteLgpd: true));

        Assert.StartsWith("jwt-token-", registro.Token);
        Assert.Equal(TipoUsuario.TATUADOR, registro.Usuario.TipoUsuario);

        var login = await service.LoginAsync(new LoginRequest("bernardo@inkfy.dev", "SenhaForte123!"));
        Assert.Equal(registro.Usuario.Id, login.Usuario.Id);
    }

    [Fact]
    public async Task Registrar_EmailDuplicado_DeveLancarConflitoException()
    {
        var repo = new InMemoryUsuarioRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        var request = new RegistrarUsuarioRequest(
            Nome: "Alex",
            Email: "duplicado@inkfy.dev",
            Senha: "SenhaForte123!",
            DataNascimento: new DateOnly(1999, 6, 1),
            TipoUsuario: TipoUsuario.CLIENTE,
            AceiteLgpd: true);

        await service.RegistrarAsync(request);

        await Assert.ThrowsAsync<ConflitoException>(() => service.RegistrarAsync(request));
    }

    [Fact]
    public async Task Login_SenhaIncorreta_DeveLancarNaoAutorizadoException()
    {
        var repo = new InMemoryUsuarioRepository();
        var service = new AuthService(repo, new FakePasswordHasher(), new FakeJwtGenerator());

        await service.RegistrarAsync(new RegistrarUsuarioRequest(
            Nome: "Alex",
            Email: "alex@inkfy.dev",
            Senha: "SenhaCorreta123",
            DataNascimento: new DateOnly(1999, 6, 1),
            TipoUsuario: TipoUsuario.AMBOS,
            AceiteLgpd: true));

        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            service.LoginAsync(new LoginRequest("alex@inkfy.dev", "SenhaErrada")));
    }

    private sealed class InMemoryUsuarioRepository : IUsuarioRepository
    {
        private readonly List<Usuario> _usuarios = new();

        public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_usuarios.FirstOrDefault(u => u.Id == id));

        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(_usuarios.FirstOrDefault(u => u.Email == email));

        public Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(_usuarios.Any(u => u.Email == email));

        public Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default)
        {
            _usuarios.Add(usuario);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string senha) => $"HASH::{senha}";
        public bool Verificar(string senha, string senhaHash) => senhaHash == $"HASH::{senha}";
    }

    private sealed class FakeJwtGenerator : IJwtTokenGenerator
    {
        public (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario) =>
            ($"jwt-token-{usuario.Id}", DateTime.UtcNow.AddHours(8));
    }
}
