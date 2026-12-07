using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Repositories;

public sealed class TatuadorRepository : ITatuadorRepository
{
    private readonly InkfyDbContext _context;

    public TatuadorRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public Task<PerfilTatuador?> ObterPorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default) =>
        _context.PerfisTatuadores
            .AsNoTracking()
            .Include(p => p.TatuadorEstilos)
                .ThenInclude(te => te.Estilo)
            .FirstOrDefaultAsync(p => p.Id == tatuadorId, cancellationToken);

    public Task<PerfilTatuador?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default) =>
        _context.PerfisTatuadores
            .Include(p => p.TatuadorEstilos)
                .ThenInclude(te => te.Estilo)
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, cancellationToken);

    public async Task SalvarPerfilComEstilosAsync(
        PerfilTatuador perfil,
        bool ehNovo,
        IReadOnlyCollection<Guid> estiloIds,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        if (ehNovo)
        {
            await _context.PerfisTatuadores.AddAsync(perfil, cancellationToken);
        }
        else
        {
            _context.PerfisTatuadores.Update(perfil);

            var estilosAtuais = await _context.TatuadorEstilos
                .Where(te => te.TatuadorId == perfil.Id)
                .ToListAsync(cancellationToken);

            if (estilosAtuais.Count > 0)
                _context.TatuadorEstilos.RemoveRange(estilosAtuais);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var novosVinculos = estiloIds.Select(estiloId => new TatuadorEstilo
        {
            TatuadorId = perfil.Id,
            EstiloId = estiloId
        });

        await _context.TatuadorEstilos.AddRangeAsync(novosVinculos, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}

public sealed class DisponibilidadeRepository : IDisponibilidadeRepository
{
    private readonly InkfyDbContext _context;

    public DisponibilidadeRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DisponibilidadeAgenda>> ListarPorTatuadorIdAsync(
        Guid tatuadorId,
        CancellationToken cancellationToken = default) =>
        await _context.DisponibilidadesAgenda
            .AsNoTracking()
            .Where(d => d.TatuadorId == tatuadorId)
            .OrderBy(d => d.DiaSemana)
            .ThenBy(d => d.DataEspecifica)
            .ThenBy(d => d.HoraInicio)
            .ToListAsync(cancellationToken);

    public Task<DisponibilidadeAgenda?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.DisponibilidadesAgenda
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task AdicionarAsync(DisponibilidadeAgenda disponibilidade, CancellationToken cancellationToken = default)
    {
        await _context.DisponibilidadesAgenda.AddAsync(disponibilidade, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(DisponibilidadeAgenda disponibilidade, CancellationToken cancellationToken = default)
    {
        _context.DisponibilidadesAgenda.Remove(disponibilidade);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
