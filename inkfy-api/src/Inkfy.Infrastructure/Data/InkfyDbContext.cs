using Inkfy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Data;

public class InkfyDbContext : DbContext
{
    public InkfyDbContext(DbContextOptions<InkfyDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PerfilTatuador> PerfisTatuadores => Set<PerfilTatuador>();
    public DbSet<DisponibilidadeAgenda> DisponibilidadesAgenda => Set<DisponibilidadeAgenda>();
    public DbSet<Estilo> Estilos => Set<Estilo>();
    public DbSet<TatuadorEstilo> TatuadorEstilos => Set<TatuadorEstilo>();
    public DbSet<ItemPortfolio> Portfolio => Set<ItemPortfolio>();
    public DbSet<ConversaChat> ConversasChat => Set<ConversaChat>();
    public DbSet<MensagemChat> MensagensChat => Set<MensagemChat>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<TransacaoPagamento> TransacoesPagamento => Set<TransacaoPagamento>();
    public DbSet<EventoRelampago> EventosRelampago => Set<EventoRelampago>();
    public DbSet<LancamentoFinanceiro> LancamentosFinanceiros => Set<LancamentoFinanceiro>();
    public DbSet<Avaliacao> Avaliacoes => Set<Avaliacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InkfyDbContext).Assembly);
    }
}
