using Inkfy.Application.DTOs.Auth;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Senha) || request.Senha.Length < 8)
            throw new RegraDeNegocioException("A senha deve conter no mínimo 8 caracteres.");

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        if (await _usuarioRepository.EmailExisteAsync(emailNormalizado, cancellationToken))
            throw new ConflitoException("Já existe um usuário cadastrado com este e-mail.");

        var senhaHash = _passwordHasher.Hash(request.Senha);

        var usuario = Usuario.Criar(
            nome: request.Nome,
            email: emailNormalizado,
            senhaHash: senhaHash,
            dataNascimento: request.DataNascimento,
            tipoUsuario: request.TipoUsuario,
            aceiteLgpd: request.AceiteLgpd);

        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);

        var (token, expiraEm) = _jwtTokenGenerator.GerarToken(usuario);
        return new AuthResponse(token, expiraEm, MapearUsuario(usuario));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
            throw new NaoAutorizadoException("E-mail e senha são obrigatórios.");

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado, cancellationToken);

        if (usuario is null || !usuario.Ativo || !_passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
            throw new NaoAutorizadoException("E-mail ou senha inválidos.");

        var (token, expiraEm) = _jwtTokenGenerator.GerarToken(usuario);
        return new AuthResponse(token, expiraEm, MapearUsuario(usuario));
    }

    public async Task<UsuarioResponse> ObterUsuarioPorIdAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Usuário não encontrado.");

        return MapearUsuario(usuario);
    }

    private static UsuarioResponse MapearUsuario(Usuario usuario) =>
        new(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.DataNascimento,
            usuario.TipoUsuario,
            usuario.AceiteLgpd,
            usuario.CriadoEm);
}
