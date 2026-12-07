using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Repositories;

public sealed class PortfolioRepository : IPortfolioRepository
{
    private readonly InkfyDbContext _context;

    public PortfolioRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ItemPortfolio>> ListarPorTatuadorIdAsync(
        Guid tatuadorId,
        bool? apenasCicatrizadas = null,
        bool? apenasFlashes = null,
        Guid? estiloId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Portfolio
            .AsNoTracking()
            .Include(i => i.Estilo)
            .Where(i => i.TatuadorId == tatuadorId);

        if (apenasCicatrizadas == true)
            query = query.Where(i => i.Cicatrizada);

        if (apenasFlashes == true)
            query = query.Where(i => i.EhFlash && i.DisponivelReserva);

        if (estiloId.HasValue)
            query = query.Where(i => i.EstiloId == estiloId.Value);

        return await query
            .OrderByDescending(i => i.CriadoEm)
            .ToListAsync(cancellationToken);
    }

    public Task<ItemPortfolio?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Portfolio
            .Include(i => i.Estilo)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task AdicionarAsync(ItemPortfolio item, CancellationToken cancellationToken = default)
    {
        await _context.Portfolio.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(ItemPortfolio item, CancellationToken cancellationToken = default)
    {
        _context.Portfolio.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
