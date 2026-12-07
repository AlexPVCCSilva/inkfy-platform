namespace Inkfy.Domain.Enums;

public enum TipoUsuario
{
    CLIENTE,
    TATUADOR,
    AMBOS
}

public enum TipoSinal
{
    PERCENTUAL,
    FIXO
}

public enum TipoMensagem
{
    TEXTO,
    IMAGEM,
    PROPOSTA_ORCAMENTO
}

public enum StatusAgendamento
{
    PRE_RESERVA,
    CONFIRMADO,
    CONCLUIDO,
    CANCELADO_REEMBOLSADO,
    CANCELADO_RETIDO,
    NO_SHOW
}

public enum MetodoPagamento
{
    PIX,
    CARTAO
}

public enum StatusPagamento
{
    PENDENTE,
    PAGO,
    ESTORNADO,
    RETIDO
}

public enum TipoLancamentoFinanceiro
{
    RECEITA,
    DESPESA
}
