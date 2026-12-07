using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class ItemPortfolio
{
    public Guid Id { get; private set; }
    public Guid TatuadorId { get; private set; }
    public Guid EstiloId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string UrlImagem { get; private set; } = string.Empty;
    public bool Cicatrizada { get; private set; }
    public bool EhFlash { get; private set; }
    public decimal? PrecoFlash { get; private set; }
    public decimal? TamanhoCm { get; private set; }
    public bool DisponivelReserva { get; private set; }
    public DateTime CriadoEm { get; private set; }

    public PerfilTatuador Tatuador { get; private set; } = null!;
    public Estilo Estilo { get; private set; } = null!;

    private ItemPortfolio() { }

    public static ItemPortfolio Criar(
        Guid tatuadorId,
        Guid estiloId,
        string titulo,
        string urlImagem,
        bool cicatrizada = false,
        bool ehFlash = false,
        decimal? precoFlash = null,
        decimal? tamanhoCm = null,
        bool? disponivelReserva = null)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new RegraDeNegocioException("O título do item de portfólio é obrigatório.");

        if (string.IsNullOrWhiteSpace(urlImagem) || !Uri.TryCreate(urlImagem.Trim(), UriKind.Absolute, out _))
            throw new RegraDeNegocioException("Informe uma URL de imagem válida.");

        if (tamanhoCm.HasValue && tamanhoCm.Value <= 0)
            throw new RegraDeNegocioException("O tamanho em centímetros deve ser maior que zero.");

        if (ehFlash)
        {
            if (!precoFlash.HasValue || precoFlash.Value <= 0)
                throw new RegraDeNegocioException("Para itens do tipo Flash, o preço deve ser informado e maior que zero.");
        }
        else if (precoFlash.HasValue && precoFlash.Value < 0)
        {
            throw new RegraDeNegocioException("O preço não pode ser negativo.");
        }

        return new ItemPortfolio
        {
            Id = Guid.NewGuid(),
            TatuadorId = tatuadorId,
            EstiloId = estiloId,
            Titulo = titulo.Trim(),
            UrlImagem = urlImagem.Trim(),
            Cicatrizada = cicatrizada,
            EhFlash = ehFlash,
            PrecoFlash = ehFlash ? precoFlash : null,
            TamanhoCm = tamanhoCm,
            DisponivelReserva = ehFlash && (disponivelReserva ?? true),
            CriadoEm = DateTime.UtcNow
        };
    }

    public void MarcarIndisponivelParaReserva() => DisponivelReserva = false;
    public void MarcarDisponivelParaReserva()
    {
        if (!EhFlash)
            throw new RegraDeNegocioException("Apenas desenhos do tipo Flash podem ser disponibilizados para reserva direta.");

        DisponivelReserva = true;
    }
}
