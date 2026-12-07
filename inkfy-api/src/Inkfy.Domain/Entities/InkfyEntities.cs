using Inkfy.Domain.Enums;

namespace Inkfy.Domain.Entities;

public class Estilo
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public ICollection<TatuadorEstilo> TatuadorEstilos { get; set; } = new List<TatuadorEstilo>();
}

public class TatuadorEstilo
{
    public Guid TatuadorId { get; set; }
    public Guid EstiloId { get; set; }

    public PerfilTatuador Tatuador { get; set; } = null!;
    public Estilo Estilo { get; set; } = null!;
}

public class ConversaChat
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Guid TatuadorId { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }

    public Usuario Cliente { get; set; } = null!;
    public PerfilTatuador Tatuador { get; set; } = null!;
    public ICollection<MensagemChat> Mensagens { get; set; } = new List<MensagemChat>();
}

public class MensagemChat
{
    public Guid Id { get; set; }
    public Guid ConversaId { get; set; }
    public Guid RemetenteId { get; set; }
    public TipoMensagem TipoMensagem { get; set; } = TipoMensagem.TEXTO;
    public string? Conteudo { get; set; }
    public string? UrlAnexo { get; set; }
    public decimal? ValorTotalProposta { get; set; }
    public decimal? ValorSinalProposta { get; set; }
    public DateTime? DataSugerida { get; set; }
    public int? DuracaoMinutos { get; set; }
    public bool Lida { get; set; }
    public DateTime EnviadaEm { get; set; }

    public ConversaChat Conversa { get; set; } = null!;
    public Usuario Remetente { get; set; } = null!;
}

public class EventoRelampago
{
    public Guid Id { get; set; }
    public Guid TatuadorId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateTime DataHoraSessao { get; set; }
    public decimal PercentualDesconto { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; }

    public PerfilTatuador Tatuador { get; set; } = null!;
}

public class Avaliacao
{
    public Guid Id { get; set; }
    public Guid AgendamentoId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid TatuadorId { get; set; }
    public byte Nota { get; set; }
    public string? Comentario { get; set; }
    public string? UrlFotoCicatrizada { get; set; }
    public DateTime CriadoEm { get; set; }

    public Agendamento Agendamento { get; set; } = null!;
    public Usuario Cliente { get; set; } = null!;
    public PerfilTatuador Tatuador { get; set; } = null!;
}
