using Inkfy.Domain.Exceptions;

namespace Inkfy.Domain.Entities;

public class DisponibilidadeAgenda
{
    public Guid Id { get; private set; }
    public Guid TatuadorId { get; private set; }
    public byte? DiaSemana { get; private set; }
    public DateOnly? DataEspecifica { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFim { get; private set; }
    public bool Bloqueado { get; private set; }
    public string? Motivo { get; private set; }

    public PerfilTatuador Tatuador { get; private set; } = null!;

    private DisponibilidadeAgenda() { }

    public static DisponibilidadeAgenda Criar(
        Guid tatuadorId,
        byte? diaSemana,
        DateOnly? dataEspecifica,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        bool bloqueado = false,
        string? motivo = null)
    {
        if (diaSemana is null && dataEspecifica is null)
            throw new RegraDeNegocioException("Informe o dia da semana (0 a 6) ou uma data específica.");

        if (diaSemana is not null && dataEspecifica is not null)
            throw new RegraDeNegocioException("Informe apenas o dia da semana ou a data específica, nunca ambos.");

        if (diaSemana is > 6)
            throw new RegraDeNegocioException("O dia da semana deve estar entre 0 (Domingo) e 6 (Sábado).");

        if (horaFim <= horaInicio)
            throw new RegraDeNegocioException("A hora final deve ser maior que a hora inicial.");

        return new DisponibilidadeAgenda
        {
            Id = Guid.NewGuid(),
            TatuadorId = tatuadorId,
            DiaSemana = diaSemana,
            DataEspecifica = dataEspecifica,
            HoraInicio = horaInicio,
            HoraFim = horaFim,
            Bloqueado = bloqueado,
            Motivo = motivo?.Trim()
        };
    }

    public bool ConflitaCom(DisponibilidadeAgenda outra)
    {
        if (TatuadorId != outra.TatuadorId)
            return false;

        var mesmoDiaSemanal = DiaSemana.HasValue && outra.DiaSemana.HasValue && DiaSemana.Value == outra.DiaSemana.Value;
        var mesmaDataEspecifica = DataEspecifica.HasValue && outra.DataEspecifica.HasValue && DataEspecifica.Value == outra.DataEspecifica.Value;

        if (!mesmoDiaSemanal && !mesmaDataEspecifica)
            return false;

        return HoraInicio < outra.HoraFim && outra.HoraInicio < HoraFim;
    }
}
