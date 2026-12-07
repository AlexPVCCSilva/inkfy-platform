using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class PerfilTatuador
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string NomeArtistico { get; private set; } = string.Empty;
    public string? Bio { get; private set; }
    public string? NomeEstudio { get; private set; }
    public string EnderecoCompleto { get; private set; } = string.Empty;
    public decimal Latitude { get; private set; }
    public decimal Longitude { get; private set; }
    public TipoSinal TipoSinal { get; private set; } = TipoSinal.PERCENTUAL;
    public decimal ValorSinal { get; private set; } = 30.00m;
    public int PrazoCancelamentoHoras { get; private set; } = 48;
    public string? ChavePix { get; private set; }
    public decimal NotaMedia { get; private set; } = 0.00m;
    public int TotalAvaliacoes { get; private set; } = 0;

    public Usuario Usuario { get; private set; } = null!;
    public ICollection<TatuadorEstilo> TatuadorEstilos { get; private set; } = new List<TatuadorEstilo>();
    public ICollection<DisponibilidadeAgenda> Disponibilidades { get; private set; } = new List<DisponibilidadeAgenda>();
    public ICollection<ItemPortfolio> Portfolio { get; private set; } = new List<ItemPortfolio>();

    private PerfilTatuador() { }

    public static PerfilTatuador Criar(
        Guid usuarioId,
        string nomeArtistico,
        string enderecoCompleto,
        decimal latitude,
        decimal longitude,
        string? bio = null,
        string? nomeEstudio = null,
        TipoSinal tipoSinal = TipoSinal.PERCENTUAL,
        decimal valorSinal = 30.00m,
        int prazoCancelamentoHoras = 48,
        string? chavePix = null)
    {
        if (string.IsNullOrWhiteSpace(nomeArtistico))
            throw new RegraDeNegocioException("O nome artístico é obrigatório.");

        if (string.IsNullOrWhiteSpace(enderecoCompleto))
            throw new RegraDeNegocioException("O endereço completo é obrigatório.");

        ValidarCoordenadas(latitude, longitude);
        ValidarRegraSinal(tipoSinal, valorSinal);

        if (prazoCancelamentoHoras < 0)
            throw new RegraDeNegocioException("O prazo de cancelamento não pode ser negativo.");

        return new PerfilTatuador
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            NomeArtistico = nomeArtistico.Trim(),
            Bio = bio?.Trim(),
            NomeEstudio = nomeEstudio?.Trim(),
            EnderecoCompleto = enderecoCompleto.Trim(),
            Latitude = latitude,
            Longitude = longitude,
            TipoSinal = tipoSinal,
            ValorSinal = valorSinal,
            PrazoCancelamentoHoras = prazoCancelamentoHoras,
            ChavePix = chavePix?.Trim(),
            NotaMedia = 0.00m,
            TotalAvaliacoes = 0
        };
    }

    public void Atualizar(
        string nomeArtistico,
        string enderecoCompleto,
        decimal latitude,
        decimal longitude,
        string? bio,
        string? nomeEstudio,
        TipoSinal tipoSinal,
        decimal valorSinal,
        int prazoCancelamentoHoras,
        string? chavePix)
    {
        if (string.IsNullOrWhiteSpace(nomeArtistico))
            throw new RegraDeNegocioException("O nome artístico é obrigatório.");

        if (string.IsNullOrWhiteSpace(enderecoCompleto))
            throw new RegraDeNegocioException("O endereço completo é obrigatório.");

        ValidarCoordenadas(latitude, longitude);
        ValidarRegraSinal(tipoSinal, valorSinal);

        if (prazoCancelamentoHoras < 0)
            throw new RegraDeNegocioException("O prazo de cancelamento não pode ser negativo.");

        NomeArtistico = nomeArtistico.Trim();
        Bio = bio?.Trim();
        NomeEstudio = nomeEstudio?.Trim();
        EnderecoCompleto = enderecoCompleto.Trim();
        Latitude = latitude;
        Longitude = longitude;
        TipoSinal = tipoSinal;
        ValorSinal = valorSinal;
        PrazoCancelamentoHoras = prazoCancelamentoHoras;
        ChavePix = chavePix?.Trim();
    }

    public decimal CalcularValorSinal(decimal valorTotalOrcamento)
    {
        if (valorTotalOrcamento <= 0)
            throw new RegraDeNegocioException("O valor total do orçamento deve ser maior que zero.");

        return TipoSinal switch
        {
            TipoSinal.PERCENTUAL => Math.Round(valorTotalOrcamento * (ValorSinal / 100m), 2, MidpointRounding.AwayFromZero),
            TipoSinal.FIXO => Math.Min(ValorSinal, valorTotalOrcamento),
            _ => throw new RegraDeNegocioException("Tipo de sinal inválido.")
        };
    }

    private static void ValidarCoordenadas(decimal latitude, decimal longitude)
    {
        if (latitude < -90m || latitude > 90m)
            throw new RegraDeNegocioException("Latitude inválida. Deve estar entre -90 e 90.");

        if (longitude < -180m || longitude > 180m)
            throw new RegraDeNegocioException("Longitude inválida. Deve estar entre -180 e 180.");
    }

    private static void ValidarRegraSinal(TipoSinal tipoSinal, decimal valorSinal)
    {
        if (valorSinal < 0)
            throw new RegraDeNegocioException("O valor do sinal não pode ser negativo.");

        if (tipoSinal == TipoSinal.PERCENTUAL && valorSinal > 100)
            throw new RegraDeNegocioException("O percentual de sinal deve estar entre 0% e 100%.");
    }
}
