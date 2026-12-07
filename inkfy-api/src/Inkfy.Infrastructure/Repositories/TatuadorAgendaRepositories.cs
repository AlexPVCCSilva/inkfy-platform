using System.Data;
using Inkfy.Application.DTOs.Auth;
using Inkfy.Application.DTOs.Tatuadores;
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

    public async Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(
        ExplorarTatuadoresQuery query,
        CancellationToken cancellationToken = default)
    {
        var distanciasPorId = new Dictionary<Guid, double>();

        var connection = _context.Database.GetDbConnection();
        var deveFechar = connection.State != ConnectionState.Open;
        if (deveFechar)
            await connection.OpenAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT p.id,
                       ROUND(ST_Distance_Sphere(POINT(p.longitude, p.latitude), POINT(@lng, @lat)) / 1000, 2) AS distancia_km
                FROM TB_PERFIS_TATUADORES p
                INNER JOIN TB_USUARIOS u ON u.id = p.usuario_id
                WHERE u.ativo = 1
                  AND (ST_Distance_Sphere(POINT(p.longitude, p.latitude), POINT(@lng, @lat)) / 1000) <= @raioKm
                ORDER BY distancia_km ASC
                """;

            var pLat = command.CreateParameter();
            pLat.ParameterName = "@lat";
            pLat.Value = query.Latitude;
            command.Parameters.Add(pLat);

            var pLng = command.CreateParameter();
            pLng.ParameterName = "@lng";
            pLng.Value = query.Longitude;
            command.Parameters.Add(pLng);

            var pRaio = command.CreateParameter();
            pRaio.ParameterName = "@raioKm";
            pRaio.Value = query.RaioKm;
            command.Parameters.Add(pRaio);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var id = Guid.Parse(reader.GetValue(0).ToString()!);
                var distanciaKm = Convert.ToDouble(reader.GetValue(1));
                distanciasPorId[id] = distanciaKm;
            }
        }
        finally
        {
            if (deveFechar)
                await connection.CloseAsync();
        }

        if (distanciasPorId.Count == 0)
            return Array.Empty<TatuadorExplorarResponse>();

        var idsNoRaio = distanciasPorId.Keys.ToList();
        var q = _context.PerfisTatuadores
            .AsNoTracking()
            .Include(p => p.TatuadorEstilos)
                .ThenInclude(te => te.Estilo)
            .Include(p => p.Portfolio)
            .Where(p => idsNoRaio.Contains(p.Id));

        if (query.EstiloIds is { Count: > 0 })
        {
            var estilosFiltro = query.EstiloIds.Distinct().ToList();
            q = q.Where(p => p.TatuadorEstilos.Any(te => estilosFiltro.Contains(te.EstiloId)));
        }

        if (query.ApenasComFlash)
        {
            q = q.Where(p => p.Portfolio.Any(item => item.EhFlash && item.DisponivelReserva));
        }

        var perfis = await q.ToListAsync(cancellationToken);

        return perfis
            .Select(p => new TatuadorExplorarResponse(
                Id: p.Id,
                NomeArtistico: p.NomeArtistico,
                Bio: p.Bio,
                NomeEstudio: p.NomeEstudio,
                EnderecoCompleto: p.EnderecoCompleto,
                Latitude: p.Latitude,
                Longitude: p.Longitude,
                DistanciaKm: distanciasPorId[p.Id],
                TipoSinal: p.TipoSinal,
                ValorSinal: p.ValorSinal,
                NotaMedia: p.NotaMedia,
                TotalAvaliacoes: p.TotalAvaliacoes,
                QuantidadeFlashesDisponiveis: p.Portfolio.Count(item => item.EhFlash && item.DisponivelReserva),
                Estilos: p.TatuadorEstilos
                    .Where(te => te.Estilo is not null)
                    .Select(te => new EstiloResponse(te.Estilo.Id, te.Estilo.Nome))
                    .OrderBy(e => e.Nome)
                    .ToList()))
            .OrderBy(r => r.DistanciaKm)
            .ToList();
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
