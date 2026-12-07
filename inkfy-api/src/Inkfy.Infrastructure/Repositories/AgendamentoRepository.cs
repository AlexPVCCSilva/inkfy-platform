using System.Data;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Inkfy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Repositories;

public sealed class AgendamentoRepository : IAgendamentoRepository
{
    private readonly InkfyDbContext _context;

    public AgendamentoRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public async Task CriarPreReservaAtomicaAsync(
        Agendamento agendamento,
        TransacaoPagamento transacao,
        Guid? flashIdParaReservar,
        CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;

        await using var transaction = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        // 1. Libera pré-reservas expiradas (> 15 min) deste tatuador e seus flashes
        var expirados = await _context.Agendamentos
            .Include(a => a.Flash)
            .Where(a => a.TatuadorId == agendamento.TatuadorId
                     && a.Status == StatusAgendamento.PRE_RESERVA
                     && a.ExpiraEm.HasValue
                     && a.ExpiraEm.Value <= agora)
            .ToListAsync(cancellationToken);

        foreach (var exp in expirados)
        {
            exp.Cancelar(agora);
            if (exp.Flash is not null && exp.Flash.EhFlash)
                exp.Flash.MarcarDisponivelParaReserva();
        }

        if (expirados.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);

        // 2. Verifica sobreposição contra agendamentos ativos (CONFIRMADO ou PRE_RESERVA vigente)
        var existeConflito = await _context.Agendamentos
            .AnyAsync(a => a.TatuadorId == agendamento.TatuadorId
                        && (a.Status == StatusAgendamento.CONFIRMADO
                            || (a.Status == StatusAgendamento.PRE_RESERVA && a.ExpiraEm > agora))
                        && a.DataHoraInicio < agendamento.DataHoraFim
                        && agendamento.DataHoraInicio < a.DataHoraFim,
                cancellationToken);

        if (existeConflito)
            throw new ConflitoException("Já existe um agendamento ou pré-reserva ativa conflitando com este horário.");

        // 3. Bloqueia o Flash atomicamente para evitar dupla reserva concorrente
        if (flashIdParaReservar.HasValue)
        {
            var flash = await _context.Portfolio
                .FirstOrDefaultAsync(p => p.Id == flashIdParaReservar.Value, cancellationToken)
                ?? throw new RecursoNaoEncontradoException("Desenho Flash não encontrado.");

            if (!flash.DisponivelReserva)
                throw new ConflitoException("Este Flash acabou de ser reservado por outro cliente.");

            flash.MarcarIndisponivelParaReserva();
        }

        await _context.Agendamentos.AddAsync(agendamento, cancellationToken);
        await _context.TransacoesPagamento.AddAsync(transacao, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<(Agendamento Agendamento, TransacaoPagamento? Transacao)?> ObterComPagamentoPorIdAsync(
        Guid agendamentoId,
        CancellationToken cancellationToken = default)
    {
        var agendamento = await _context.Agendamentos
            .FirstOrDefaultAsync(a => a.Id == agendamentoId, cancellationToken);

        if (agendamento is null) return null;

        var transacao = await _context.TransacoesPagamento
            .FirstOrDefaultAsync(t => t.AgendamentoId == agendamentoId, cancellationToken);

        return (agendamento, transacao);
    }

    public async Task<(Agendamento Agendamento, TransacaoPagamento Transacao)?> ObterPorGatewayTxIdAsync(
        string gatewayTxId,
        CancellationToken cancellationToken = default)
    {
        var transacao = await _context.TransacoesPagamento
            .Include(t => t.Agendamento)
            .FirstOrDefaultAsync(t => t.GatewayTxId == gatewayTxId, cancellationToken);

        if (transacao is null) return null;

        return (transacao.Agendamento, transacao);
    }

    public async Task<IReadOnlyList<(Agendamento Agendamento, TransacaoPagamento? Transacao)>> ListarPorUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tatuador = await _context.PerfisTatuadores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, cancellationToken);

        var tatuadorId = tatuador?.Id;

        var agendamentos = await _context.Agendamentos
            .AsNoTracking()
            .Where(a => a.ClienteId == usuarioId || (tatuadorId.HasValue && a.TatuadorId == tatuadorId.Value))
            .OrderByDescending(a => a.DataHoraInicio)
            .ToListAsync(cancellationToken);

        if (agendamentos.Count == 0)
            return Array.Empty<(Agendamento, TransacaoPagamento?)>();

        var ids = agendamentos.Select(a => a.Id).ToList();
        var transacoes = await _context.TransacoesPagamento
            .AsNoTracking()
            .Where(t => ids.Contains(t.AgendamentoId))
            .ToListAsync(cancellationToken);

        var porAgendamento = transacoes.ToDictionary(t => t.AgendamentoId);

        return agendamentos
            .Select(a => (a, porAgendamento.TryGetValue(a.Id, out var t) ? t : null))
            .ToList();
    }

    public async Task SalvarAlteracoesComLancamentoAsync(
        Agendamento agendamento,
        TransacaoPagamento? transacao,
        LancamentoFinanceiro? lancamentoFinanceiro,
        bool liberarFlash,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        _context.Agendamentos.Update(agendamento);

        if (transacao is not null)
            _context.TransacoesPagamento.Update(transacao);

        if (lancamentoFinanceiro is not null)
            await _context.LancamentosFinanceiros.AddAsync(lancamentoFinanceiro, cancellationToken);

        if (liberarFlash && agendamento.FlashId.HasValue)
        {
            var flash = await _context.Portfolio
                .FirstOrDefaultAsync(p => p.Id == agendamento.FlashId.Value, cancellationToken);

            if (flash is not null && flash.EhFlash)
                flash.MarcarDisponivelParaReserva();
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
