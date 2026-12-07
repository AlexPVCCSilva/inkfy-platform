using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkfy.Infrastructure.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly InkfyDbContext _context;

    public UsuarioRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Usuarios.AsNoTracking().AnyAsync(u => u.Email == email, cancellationToken);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        await _context.Usuarios.AddAsync(usuario, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public sealed class EstiloRepository : IEstiloRepository
{
    private readonly InkfyDbContext _context;

    public EstiloRepository(InkfyDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Estilo>> ListarTodosAsync(CancellationToken cancellationToken = default) =>
        await _context.Estilos.AsNoTracking().OrderBy(e => e.Nome).ToListAsync(cancellationToken);
}
