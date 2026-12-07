using Inkfy.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inkfy.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("TB_USUARIOS");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id).HasColumnName("id").HasColumnType("char(36)").IsRequired();
        builder.Property(u => u.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
        builder.Property(u => u.SenhaHash).HasColumnName("senha_hash").HasMaxLength(255).IsRequired();
        builder.Property(u => u.DataNascimento).HasColumnName("data_nascimento").HasColumnType("date").IsRequired();
        builder.Property(u => u.TipoUsuario).HasColumnName("tipo_usuario").HasConversion<string>().IsRequired();
        builder.Property(u => u.AceiteLgpd).HasColumnName("aceite_lgpd").IsRequired();
        builder.Property(u => u.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(u => u.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime").IsRequired();

        builder.HasIndex(u => u.Email).IsUnique();
    }
}

public class PerfilTatuadorConfiguration : IEntityTypeConfiguration<PerfilTatuador>
{
    public void Configure(EntityTypeBuilder<PerfilTatuador> builder)
    {
        builder.ToTable("TB_PERFIS_TATUADORES");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id").HasColumnType("char(36)").IsRequired();
        builder.Property(p => p.UsuarioId).HasColumnName("usuario_id").HasColumnType("char(36)").IsRequired();
        builder.Property(p => p.NomeArtistico).HasColumnName("nome_artistico").HasMaxLength(120).IsRequired();
        builder.Property(p => p.Bio).HasColumnName("bio").HasColumnType("text");
        builder.Property(p => p.NomeEstudio).HasColumnName("nome_estudio").HasMaxLength(150);
        builder.Property(p => p.EnderecoCompleto).HasColumnName("endereco_completo").HasMaxLength(255).IsRequired();
        builder.Property(p => p.Latitude).HasColumnName("latitude").HasPrecision(10, 8).IsRequired();
        builder.Property(p => p.Longitude).HasColumnName("longitude").HasPrecision(11, 8).IsRequired();
        builder.Property(p => p.TipoSinal).HasColumnName("tipo_sinal").HasConversion<string>().IsRequired();
        builder.Property(p => p.ValorSinal).HasColumnName("valor_sinal").HasPrecision(10, 2).IsRequired();
        builder.Property(p => p.PrazoCancelamentoHoras).HasColumnName("prazo_cancelamento_horas").IsRequired();
        builder.Property(p => p.ChavePix).HasColumnName("chave_pix").HasMaxLength(150);
        builder.Property(p => p.NotaMedia).HasColumnName("nota_media").HasPrecision(3, 2).IsRequired();
        builder.Property(p => p.TotalAvaliacoes).HasColumnName("total_avaliacoes").IsRequired();

        builder.HasIndex(p => p.UsuarioId).IsUnique();
        builder.HasOne(p => p.Usuario)
            .WithOne(u => u.PerfilTatuador)
            .HasForeignKey<PerfilTatuador>(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class EstiloConfiguration : IEntityTypeConfiguration<Estilo>
{
    public void Configure(EntityTypeBuilder<Estilo> builder)
    {
        builder.ToTable("TB_ESTILOS");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasColumnType("char(36)").IsRequired();
        builder.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(80).IsRequired();
        builder.HasIndex(e => e.Nome).IsUnique();
    }
}

public class TatuadorEstiloConfiguration : IEntityTypeConfiguration<TatuadorEstilo>
{
    public void Configure(EntityTypeBuilder<TatuadorEstilo> builder)
    {
        builder.ToTable("TB_TATUADOR_ESTILOS");
        builder.HasKey(te => new { te.TatuadorId, te.EstiloId });

        builder.Property(te => te.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(te => te.EstiloId).HasColumnName("estilo_id").HasColumnType("char(36)");

        builder.HasOne(te => te.Tatuador)
            .WithMany(t => t.TatuadorEstilos)
            .HasForeignKey(te => te.TatuadorId);

        builder.HasOne(te => te.Estilo)
            .WithMany(e => e.TatuadorEstilos)
            .HasForeignKey(te => te.EstiloId);
    }
}

public class DisponibilidadeAgendaConfiguration : IEntityTypeConfiguration<DisponibilidadeAgenda>
{
    public void Configure(EntityTypeBuilder<DisponibilidadeAgenda> builder)
    {
        builder.ToTable("TB_DISPONIBILIDADE_AGENDA");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(d => d.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(d => d.DiaSemana).HasColumnName("dia_semana");
        builder.Property(d => d.DataEspecifica).HasColumnName("data_especifica").HasColumnType("date");
        builder.Property(d => d.HoraInicio).HasColumnName("hora_inicio").HasColumnType("time");
        builder.Property(d => d.HoraFim).HasColumnName("hora_fim").HasColumnType("time");
        builder.Property(d => d.Bloqueado).HasColumnName("bloqueado");
        builder.Property(d => d.Motivo).HasColumnName("motivo").HasMaxLength(255);

        builder.HasOne(d => d.Tatuador)
            .WithMany(t => t.Disponibilidades)
            .HasForeignKey(d => d.TatuadorId);
    }
}

public class ItemPortfolioConfiguration : IEntityTypeConfiguration<ItemPortfolio>
{
    public void Configure(EntityTypeBuilder<ItemPortfolio> builder)
    {
        builder.ToTable("TB_PORTFOLIO");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(p => p.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(p => p.EstiloId).HasColumnName("estilo_id").HasColumnType("char(36)");
        builder.Property(p => p.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();
        builder.Property(p => p.UrlImagem).HasColumnName("url_imagem").HasMaxLength(500).IsRequired();
        builder.Property(p => p.Cicatrizada).HasColumnName("cicatrizada");
        builder.Property(p => p.EhFlash).HasColumnName("eh_flash");
        builder.Property(p => p.PrecoFlash).HasColumnName("preco_flash").HasPrecision(10, 2);
        builder.Property(p => p.TamanhoCm).HasColumnName("tamanho_cm").HasPrecision(5, 2);
        builder.Property(p => p.DisponivelReserva).HasColumnName("disponivel_reserva");
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime");

        builder.HasOne(p => p.Tatuador).WithMany(t => t.Portfolio).HasForeignKey(p => p.TatuadorId);
        builder.HasOne(p => p.Estilo).WithMany().HasForeignKey(p => p.EstiloId);
    }
}

public class ConversaChatConfiguration : IEntityTypeConfiguration<ConversaChat>
{
    public void Configure(EntityTypeBuilder<ConversaChat> builder)
    {
        builder.ToTable("TB_CONVERSAS_CHAT");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(c => c.ClienteId).HasColumnName("cliente_id").HasColumnType("char(36)");
        builder.Property(c => c.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(c => c.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime");
        builder.Property(c => c.AtualizadoEm).HasColumnName("atualizado_em").HasColumnType("datetime");

        builder.HasIndex(c => new { c.ClienteId, c.TatuadorId }).IsUnique();
        builder.HasOne(c => c.Cliente).WithMany().HasForeignKey(c => c.ClienteId);
        builder.HasOne(c => c.Tatuador).WithMany().HasForeignKey(c => c.TatuadorId);
    }
}

public class MensagemChatConfiguration : IEntityTypeConfiguration<MensagemChat>
{
    public void Configure(EntityTypeBuilder<MensagemChat> builder)
    {
        builder.ToTable("TB_MENSAGENS_CHAT");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(m => m.ConversaId).HasColumnName("conversa_id").HasColumnType("char(36)");
        builder.Property(m => m.RemetenteId).HasColumnName("remetente_id").HasColumnType("char(36)");
        builder.Property(m => m.TipoMensagem).HasColumnName("tipo_mensagem").HasConversion<string>();
        builder.Property(m => m.Conteudo).HasColumnName("conteudo").HasColumnType("text");
        builder.Property(m => m.UrlAnexo).HasColumnName("url_anexo").HasMaxLength(500);
        builder.Property(m => m.ValorTotalProposta).HasColumnName("valor_total_proposta").HasPrecision(10, 2);
        builder.Property(m => m.ValorSinalProposta).HasColumnName("valor_sinal_proposta").HasPrecision(10, 2);
        builder.Property(m => m.DataSugerida).HasColumnName("data_sugerida").HasColumnType("datetime");
        builder.Property(m => m.DuracaoMinutos).HasColumnName("duracao_minutos");
        builder.Property(m => m.Lida).HasColumnName("lida");
        builder.Property(m => m.EnviadaEm).HasColumnName("enviada_em").HasColumnType("datetime");

        builder.HasOne(m => m.Conversa).WithMany(c => c.Mensagens).HasForeignKey(m => m.ConversaId);
        builder.HasOne(m => m.Remetente).WithMany().HasForeignKey(m => m.RemetenteId);
    }
}

public class AgendamentoConfiguration : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> builder)
    {
        builder.ToTable("TB_AGENDAMENTOS");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(a => a.ClienteId).HasColumnName("cliente_id").HasColumnType("char(36)");
        builder.Property(a => a.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(a => a.FlashId).HasColumnName("flash_id").HasColumnType("char(36)");
        builder.Property(a => a.DataHoraInicio).HasColumnName("data_hora_inicio").HasColumnType("datetime");
        builder.Property(a => a.DataHoraFim).HasColumnName("data_hora_fim").HasColumnType("datetime");
        builder.Property(a => a.ValorTotal).HasColumnName("valor_total").HasPrecision(10, 2);
        builder.Property(a => a.ValorSinal).HasColumnName("valor_sinal").HasPrecision(10, 2);
        builder.Property(a => a.Status).HasColumnName("status").HasConversion<string>();
        builder.Property(a => a.ExpiraEm).HasColumnName("expira_em").HasColumnType("datetime");
        builder.Property(a => a.DataLimiteCancelamento).HasColumnName("data_limite_cancelamento").HasColumnType("datetime");
        builder.Property(a => a.Observacoes).HasColumnName("observacoes").HasColumnType("text");
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime");

        builder.HasOne(a => a.Cliente).WithMany().HasForeignKey(a => a.ClienteId);
        builder.HasOne(a => a.Tatuador).WithMany().HasForeignKey(a => a.TatuadorId);
        builder.HasOne(a => a.Flash).WithMany().HasForeignKey(a => a.FlashId);
    }
}

public class TransacaoPagamentoConfiguration : IEntityTypeConfiguration<TransacaoPagamento>
{
    public void Configure(EntityTypeBuilder<TransacaoPagamento> builder)
    {
        builder.ToTable("TB_TRANSACOES_PAGAMENTO");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(t => t.AgendamentoId).HasColumnName("agendamento_id").HasColumnType("char(36)");
        builder.Property(t => t.GatewayTxId).HasColumnName("gateway_tx_id").HasMaxLength(150);
        builder.Property(t => t.Metodo).HasColumnName("metodo").HasConversion<string>();
        builder.Property(t => t.Valor).HasColumnName("valor").HasPrecision(10, 2);
        builder.Property(t => t.Status).HasColumnName("status").HasConversion<string>();
        builder.Property(t => t.QrCodePix).HasColumnName("qr_code_pix").HasColumnType("text");
        builder.Property(t => t.PagoEm).HasColumnName("pago_em").HasColumnType("datetime");

        builder.HasOne(t => t.Agendamento).WithMany().HasForeignKey(t => t.AgendamentoId);
    }
}

public class EventoRelampagoConfiguration : IEntityTypeConfiguration<EventoRelampago>
{
    public void Configure(EntityTypeBuilder<EventoRelampago> builder)
    {
        builder.ToTable("TB_EVENTOS_RELAMPAGO");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(e => e.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();
        builder.Property(e => e.Descricao).HasColumnName("descricao").HasColumnType("text");
        builder.Property(e => e.DataHoraSessao).HasColumnName("data_hora_sessao").HasColumnType("datetime");
        builder.Property(e => e.PercentualDesconto).HasColumnName("percentual_desconto").HasPrecision(5, 2);
        builder.Property(e => e.Ativo).HasColumnName("ativo");
        builder.Property(e => e.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime");

        builder.HasOne(e => e.Tatuador).WithMany().HasForeignKey(e => e.TatuadorId);
    }
}

public class LancamentoFinanceiroConfiguration : IEntityTypeConfiguration<LancamentoFinanceiro>
{
    public void Configure(EntityTypeBuilder<LancamentoFinanceiro> builder)
    {
        builder.ToTable("TB_LANCAMENTOS_FINANCEIROS");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(l => l.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(l => l.AgendamentoId).HasColumnName("agendamento_id").HasColumnType("char(36)");
        builder.Property(l => l.Tipo).HasColumnName("tipo").HasConversion<string>();
        builder.Property(l => l.Categoria).HasColumnName("categoria").HasMaxLength(100).IsRequired();
        builder.Property(l => l.Descricao).HasColumnName("descricao").HasMaxLength(255);
        builder.Property(l => l.Valor).HasColumnName("valor").HasPrecision(10, 2);
        builder.Property(l => l.DataCompetencia).HasColumnName("data_competencia").HasColumnType("date");

        builder.HasOne(l => l.Tatuador).WithMany().HasForeignKey(l => l.TatuadorId);
        builder.HasOne(l => l.Agendamento).WithMany().HasForeignKey(l => l.AgendamentoId);
    }
}

public class AvaliacaoConfiguration : IEntityTypeConfiguration<Avaliacao>
{
    public void Configure(EntityTypeBuilder<Avaliacao> builder)
    {
        builder.ToTable("TB_AVALIACOES");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id").HasColumnType("char(36)");
        builder.Property(a => a.AgendamentoId).HasColumnName("agendamento_id").HasColumnType("char(36)");
        builder.Property(a => a.ClienteId).HasColumnName("cliente_id").HasColumnType("char(36)");
        builder.Property(a => a.TatuadorId).HasColumnName("tatuador_id").HasColumnType("char(36)");
        builder.Property(a => a.Nota).HasColumnName("nota");
        builder.Property(a => a.Comentario).HasColumnName("comentario").HasColumnType("text");
        builder.Property(a => a.UrlFotoCicatrizada).HasColumnName("url_foto_cicatrizada").HasMaxLength(500);
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").HasColumnType("datetime");

        builder.HasIndex(a => a.AgendamentoId).IsUnique();
        builder.HasOne(a => a.Agendamento).WithMany().HasForeignKey(a => a.AgendamentoId);
        builder.HasOne(a => a.Cliente).WithMany().HasForeignKey(a => a.ClienteId);
        builder.HasOne(a => a.Tatuador).WithMany().HasForeignKey(a => a.TatuadorId);
    }
}
