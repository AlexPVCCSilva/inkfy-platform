using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class TransacaoPagamento
{
    public Guid Id { get; private set; }
    public Guid AgendamentoId { get; private set; }
    public string? GatewayTxId { get; private set; }
    public MetodoPagamento Metodo { get; private set; } = MetodoPagamento.PIX;
    public decimal Valor { get; private set; }
    public StatusPagamento Status { get; private set; } = StatusPagamento.PENDENTE;
    public string? QrCodePix { get; private set; }
    public DateTime? PagoEm { get; private set; }

    public Agendamento Agendamento { get; private set; } = null!;

    private TransacaoPagamento() { }

    public static TransacaoPagamento CriarPendente(
        Guid agendamentoId,
        decimal valor,
        MetodoPagamento metodo,
        string gatewayTxId,
        string? qrCodePix)
    {
        if (valor <= 0)
            throw new RegraDeNegocioException("O valor da transação deve ser maior que zero.");

        return new TransacaoPagamento
        {
            Id = Guid.NewGuid(),
            AgendamentoId = agendamentoId,
            GatewayTxId = gatewayTxId,
            Metodo = metodo,
            Valor = valor,
            Status = StatusPagamento.PENDENTE,
            QrCodePix = qrCodePix
        };
    }

    public void MarcarComoPago(DateTime? pagoEmUtc = null)
    {
        if (Status == StatusPagamento.PAGO) return;
        Status = StatusPagamento.PAGO;
        PagoEm = pagoEmUtc ?? DateTime.UtcNow;
    }

    public void Estornar()
    {
        Status = StatusPagamento.ESTORNADO;
    }

    public void Reter()
    {
        Status = StatusPagamento.RETIDO;
    }
}

public class LancamentoFinanceiro
{
    public Guid Id { get; private set; }
    public Guid TatuadorId { get; private set; }
    public Guid? AgendamentoId { get; private set; }
    public TipoLancamentoFinanceiro Tipo { get; private set; }
    public string Categoria { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly DataCompetencia { get; private set; }

    public PerfilTatuador Tatuador { get; private set; } = null!;
    public Agendamento? Agendamento { get; private set; }

    private LancamentoFinanceiro() { }

    public static LancamentoFinanceiro Criar(
        Guid tatuadorId,
        TipoLancamentoFinanceiro tipo,
        string categoria,
        decimal valor,
        DateOnly dataCompetencia,
        string? descricao = null,
        Guid? agendamentoId = null)
    {
        if (string.IsNullOrWhiteSpace(categoria))
            throw new RegraDeNegocioException("A categoria do lançamento financeiro é obrigatória.");

        if (valor <= 0)
            throw new RegraDeNegocioException("O valor do lançamento financeiro deve ser maior que zero.");

        return new LancamentoFinanceiro
        {
            Id = Guid.NewGuid(),
            TatuadorId = tatuadorId,
            AgendamentoId = agendamentoId,
            Tipo = tipo,
            Categoria = categoria.Trim(),
            Descricao = descricao?.Trim(),
            Valor = valor,
            DataCompetencia = dataCompetencia
        };
    }
}
