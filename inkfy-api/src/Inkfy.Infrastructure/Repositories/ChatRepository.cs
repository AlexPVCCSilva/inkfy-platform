using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Repositories;

public sealed class ChatRepository : IChatRepository
{
    private readonly InkfyDbContext _context;

    public ChatRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public Task<ConversaChat?> ObterConversaPorIdAsync(Guid conversaId, CancellationToken cancellationToken = default) =>
        _context.ConversasChat
            .Include(c => c.Cliente)
            .Include(c => c.Tatuador)
            .FirstOrDefaultAsync(c => c.Id == conversaId, cancellationToken);

    public Task<ConversaChat?> ObterConversaAsync(Guid clienteId, Guid tatuadorId, CancellationToken cancellationToken = default) =>
        _context.ConversasChat
            .Include(c => c.Cliente)
            .Include(c => c.Tatuador)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId && c.TatuadorId == tatuadorId, cancellationToken);

    public async Task<IReadOnlyList<ConversaChat>> ListarConversasDoUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default) =>
        await _context.ConversasChat
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Tatuador)
            .Where(c => c.ClienteId == usuarioId || c.Tatuador.UsuarioId == usuarioId)
            .OrderByDescending(c => c.AtualizadoEm)
            .ToListAsync(cancellationToken);

    public async Task<ConversaChat> CriarConversaAsync(ConversaChat conversa, CancellationToken cancellationToken = default)
    {
        await _context.ConversasChat.AddAsync(conversa, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return conversa;
    }

    public async Task<IReadOnlyList<MensagemChat>> ListarMensagensAsync(
        Guid conversaId,
        CancellationToken cancellationToken = default) =>
        await _context.MensagensChat
            .AsNoTracking()
            .Where(m => m.ConversaId == conversaId)
            .OrderBy(m => m.EnviadaEm)
            .ToListAsync(cancellationToken);

    public async Task AdicionarMensagemAsync(
        MensagemChat mensagem,
        ConversaChat conversa,
        CancellationToken cancellationToken = default)
    {
        await _context.MensagensChat.AddAsync(mensagem, cancellationToken);
        _context.ConversasChat.Update(conversa);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
