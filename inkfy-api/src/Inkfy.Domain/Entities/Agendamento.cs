using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class Agendamento
{
    public const int MinutosTravaPreReserva = 15;

    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public Guid TatuadorId { get; private set; }
    public Guid? FlashId { get; private set; }
    public DateTime DataHoraInicio { get; private set; }
    public DateTime DataHoraFim { get; private set; }
    public decimal ValorTotal { get; private set; }
    public decimal ValorSinal { get; private set; }
    public StatusAgendamento Status { get; private set; } = StatusAgendamento.PRE_RESERVA;
    public DateTime? ExpiraEm { get; private set; }
    public DateTime DataLimiteCancelamento { get; private set; }
    public string? Observacoes { get; private set; }
    public DateTime CriadoEm { get; private set; }

    public Usuario Cliente { get; private set; } = null!;
    public PerfilTatuador Tatuador { get; private set; } = null!;
    public ItemPortfolio? Flash { get; private set; }

    private Agendamento() { }

    public static Agendamento CriarPreReserva(
        Guid clienteId,
        Guid tatuadorId,
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        decimal valorTotal,
        decimal valorSinal,
        int prazoCancelamentoHoras = 48,
        Guid? flashId = null,
        string? observacoes = null,
        DateTime? agoraUtc = null)
    {
        var agora = agoraUtc ?? DateTime.UtcNow;

        if (dataHoraFim <= dataHoraInicio)
            throw new RegraDeNegocioException("A data/hora final deve ser maior que a data/hora inicial.");

        if (dataHoraInicio <= agora)
            throw new RegraDeNegocioException("O agendamento deve ser marcado para uma data futura.");

        if (valorTotal <= 0)
            throw new RegraDeNegocioException("O valor total do agendamento deve ser maior que zero.");

        if (valorSinal < 0 || valorSinal > valorTotal)
            throw new RegraDeNegocioException("O valor do sinal deve estar entre zero e o valor total.");

        return new Agendamento
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            TatuadorId = tatuadorId,
            FlashId = flashId,
            DataHoraInicio = dataHoraInicio,
            DataHoraFim = dataHoraFim,
            ValorTotal = valorTotal,
            ValorSinal = valorSinal,
            Status = StatusAgendamento.PRE_RESERVA,
            ExpiraEm = agora.AddMinutes(MinutosTravaPreReserva),
            DataLimiteCancelamento = dataHoraInicio.AddHours(-prazoCancelamentoHoras),
            Observacoes = observacoes?.Trim(),
            CriadoEm = agora
        };
    }

    public bool EstaExpirado(DateTime? agoraUtc = null)
    {
        var agora = agoraUtc ?? DateTime.UtcNow;
        return Status == StatusAgendamento.PRE_RESERVA && ExpiraEm.HasValue && ExpiraEm.Value <= agora;
    }

    public void ConfirmarPagamento(DateTime? agoraUtc = null)
    {
        var agora = agoraUtc ?? DateTime.UtcNow;

        if (Status != StatusAgendamento.PRE_RESERVA)
            throw new RegraDeNegocioException($"Não é possível confirmar pagamento para agendamento no status '{Status}'.");

        if (EstaExpirado(agora))
            throw new RegraDeNegocioException("A pré-reserva expirou após o prazo de 15 minutos.");

        Status = StatusAgendamento.CONFIRMADO;
        ExpiraEm = null;
    }

    /// <summary>
    /// Aplica a Política Anti-No-Show (Regra de 48h):
    /// - Antecedência >= prazo configurado: CANCELADO_REEMBOLSADO (retorna true = reembolsar 100%).
    /// - Antecedência < prazo configurado: CANCELADO_RETIDO (retorna false = reter sinal para o tatuador).
    /// </summary>
    public bool Cancelar(DateTime? agoraUtc = null)
    {
        var agora = agoraUtc ?? DateTime.UtcNow;

        if (Status != StatusAgendamento.PRE_RESERVA && Status != StatusAgendamento.CONFIRMADO)
            throw new RegraDeNegocioException($"Não é possível cancelar um agendamento no status '{Status}'.");

        if (Status == StatusAgendamento.PRE_RESERVA)
        {
            Status = StatusAgendamento.CANCELADO_REEMBOLSADO;
            ExpiraEm = null;
            return true;
        }

        if (agora <= DataLimiteCancelamento)
        {
            Status = StatusAgendamento.CANCELADO_REEMBOLSADO;
            return true;
        }

        Status = StatusAgendamento.CANCELADO_RETIDO;
        return false;
    }

    public void MarcarNoShow()
    {
        if (Status != StatusAgendamento.CONFIRMADO)
            throw new RegraDeNegocioException("Apenas agendamentos confirmados podem ser marcados como NO_SHOW.");

        Status = StatusAgendamento.NO_SHOW;
    }

    public void Concluir()
    {
        if (Status != StatusAgendamento.CONFIRMADO)
            throw new RegraDeNegocioException("Apenas agendamentos confirmados podem ser concluídos.");

        Status = StatusAgendamento.CONCLUIDO;
    }
}
