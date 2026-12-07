using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public DateOnly DataNascimento { get; private set; }
    public TipoUsuario TipoUsuario { get; private set; } = TipoUsuario.CLIENTE;
    public bool AceiteLgpd { get; private set; }
    public bool Ativo { get; private set; } = true;
    public DateTime CriadoEm { get; private set; }

    public PerfilTatuador? PerfilTatuador { get; private set; }

    // Construtor para o EF Core
    private Usuario() { }

    public static Usuario Criar(
        string nome,
        string email,
        string senhaHash,
        DateOnly dataNascimento,
        TipoUsuario tipoUsuario,
        bool aceiteLgpd,
        DateOnly? dataReferencia = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraDeNegocioException("O nome é obrigatório.");

        if (string.IsNullOrWhiteSpace(email))
            throw new RegraDeNegocioException("O e-mail é obrigatório.");

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new RegraDeNegocioException("O hash da senha é obrigatório.");

        if (!aceiteLgpd)
            throw new RegraDeNegocioException("É obrigatório aceitar os Termos de Uso e a Política de Privacidade (LGPD).");

        var hoje = dataReferencia ?? DateOnly.FromDateTime(DateTime.UtcNow);
        if (!EhMaiorDeIdade(dataNascimento, hoje))
            throw new RegraDeNegocioException("Cadastro permitido apenas para maiores de 18 anos.");

        return new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = nome.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            SenhaHash = senhaHash,
            DataNascimento = dataNascimento,
            TipoUsuario = tipoUsuario,
            AceiteLgpd = true,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };
    }

    public static bool EhMaiorDeIdade(DateOnly dataNascimento, DateOnly dataReferencia)
    {
        var idade = dataReferencia.Year - dataNascimento.Year;
        if (dataNascimento > dataReferencia.AddYears(-idade))
            idade--;

        return idade >= 18;
    }

    public void AtualizarTipoUsuario(TipoUsuario novoTipo)
    {
        TipoUsuario = novoTipo;
    }

    public void Desativar() => Ativo = false;
}
