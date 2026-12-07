using Inkfy.Application.DTOs.Portfolio;
using Inkfy.Domain.Entities;

namespace Inkfy.Application.Interfaces;

public interface IPortfolioRepository
{
    Task<IReadOnlyList<ItemPortfolio>> ListarPorTatuadorIdAsync(
        Guid tatuadorId,
        bool? apenasCicatrizadas = null,
        bool? apenasFlashes = null,
        Guid? estiloId = null,
        CancellationToken cancellationToken = default);
    Task<ItemPortfolio?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(ItemPortfolio item, CancellationToken cancellationToken = default);
    Task RemoverAsync(ItemPortfolio item, CancellationToken cancellationToken = default);
}

public interface IPortfolioService
{
    Task<ItemPortfolioResponse> AdicionarAsync(Guid usuarioId, CriarItemPortfolioRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ItemPortfolioResponse>> ListarPorTatuadorAsync(
        Guid tatuadorId,
        bool? apenasCicatrizadas = null,
        bool? apenasFlashes = null,
        Guid? estiloId = null,
        CancellationToken cancellationToken = default);
    Task RemoverAsync(Guid usuarioId, Guid itemId, CancellationToken cancellationToken = default);
}
