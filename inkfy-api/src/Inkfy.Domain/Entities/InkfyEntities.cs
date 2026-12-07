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

public class DisponibilidadeAgenda
{
    public Guid Id { get; set; }
    public Guid TatuadorId { get; set; }
    public byte? DiaSemana { get; set; }
    public DateOnly? DataEspecifica { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
    public bool Bloqueado { get; set; }
    public string? Motivo { get; set; }

    public PerfilTatuador Tatuador { get; set; } = null!;
}

public class ItemPortfolio
{
    public Guid Id { get; set; }
    public Guid TatuadorId { get; set; }
    public Guid EstiloId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string UrlImagem { get; set; } = string.Empty;
    public bool Cicatrizada { get; set; }
    public bool EhFlash { get; set; }
    public decimal? PrecoFlash { get; set; }
    public decimal? TamanhoCm { get; set; }
    public bool DisponivelReserva { get; set; }
    public DateTime CriadoEm { get; set; }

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

public class Agendamento
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Guid TatuadorId { get; set; }
    public Guid? FlashId { get; set; }
    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorSinal { get; set; }
    public StatusAgendamento Status { get; set; } = StatusAgendamento.PRE_RESERVA;
    public DateTime? ExpiraEm { get; set; }
    public DateTime DataLimiteCancelamento { get; set; }
    public string? Observacoes { get; set; }
    public DateTime CriadoEm { get; set; }

    public Usuario Cliente { get; set; } = null!;
    public PerfilTatuador Tatuador { get; set; } = null!;
    public ItemPortfolio? Flash { get; set; }
}

public class TransacaoPagamento
{
    public Guid Id { get; set; }
    public Guid AgendamentoId { get; set; }
    public string? GatewayTxId { get; set; }
    public MetodoPagamento Metodo { get; set; } = MetodoPagamento.PIX;
    public decimal Valor { get; set; }
    public StatusPagamento Status { get; set; } = StatusPagamento.PENDENTE;
    public string? QrCodePix { get; set; }
    public DateTime? PagoEm { get; set; }

    public Agendamento Agendamento { get; set; } = null!;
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

public class LancamentoFinanceiro
{
    public Guid Id { get; set; }
    public Guid TatuadorId { get; set; }
    public Guid? AgendamentoId { get; set; }
    public TipoLancamentoFinanceiro Tipo { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Valor { get; set; }
    public DateOnly DataCompetencia { get; set; }

    public PerfilTatuador Tatuador { get; set; } = null!;
    public Agendamento? Agendamento { get; set; }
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
