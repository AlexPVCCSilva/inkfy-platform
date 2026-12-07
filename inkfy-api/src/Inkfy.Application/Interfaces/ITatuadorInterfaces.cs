using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Domain.Entities;

namespace Inkfy.Application.Interfaces;

public interface ITatuadorRepository
{
    Task<PerfilTatuador?> ObterPorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default);
    Task<PerfilTatuador?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task SalvarPerfilComEstilosAsync(PerfilTatuador perfil, bool ehNovo, IReadOnlyCollection<Guid> estiloIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(ExplorarTatuadoresQuery query, CancellationToken cancellationToken = default);
}

public interface IDisponibilidadeRepository
{
    Task<IReadOnlyList<DisponibilidadeAgenda>> ListarPorTatuadorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default);
    Task<DisponibilidadeAgenda?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(DisponibilidadeAgenda disponibilidade, CancellationToken cancellationToken = default);
    Task RemoverAsync(DisponibilidadeAgenda disponibilidade, CancellationToken cancellationToken = default);
}

public interface ITatuadorService
{
    Task<PerfilTatuadorResponse> CriarOuAtualizarMeuPerfilAsync(Guid usuarioId, CriarAtualizarPerfilTatuadorRequest request, CancellationToken cancellationToken = default);
    Task<PerfilTatuadorResponse> ObterMeuPerfilAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<PerfilTatuadorResponse> ObterPorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(ExplorarTatuadoresQuery query, CancellationToken cancellationToken = default);
}

public interface IDisponibilidadeService
{
    Task<DisponibilidadeResponse> AdicionarAsync(Guid usuarioId, CriarDisponibilidadeRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DisponibilidadeResponse>> ListarMinhaAgendaAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DisponibilidadeResponse>> ListarPorTatuadorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid usuarioId, Guid disponibilidadeId, CancellationToken cancellationToken = default);
}
