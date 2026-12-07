using Inkfy.Application.DTOs.Portfolio;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Application.Services;

public sealed class PortfolioService : IPortfolioService
{
    private readonly ITatuadorRepository _tatuadorRepository;
    private readonly IEstiloRepository _estiloRepository;
    private readonly IPortfolioRepository _portfolioRepository;

    public PortfolioService(
        ITatuadorRepository tatuadorRepository,
        IEstiloRepository estiloRepository,
        IPortfolioRepository portfolioRepository)
    {
        _tatuadorRepository = tatuadorRepository;
        _estiloRepository = estiloRepository;
        _portfolioRepository = portfolioRepository;
    }

    public async Task<ItemPortfolioResponse> AdicionarAsync(
        Guid usuarioId,
        CriarItemPortfolioRequest request,
        CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Configure seu perfil de tatuador antes de publicar no portfólio.");

        var estilos = await _estiloRepository.ListarTodosAsync(cancellationToken);
        var estilo = estilos.FirstOrDefault(e => e.Id == request.EstiloId)
            ?? throw new RegraDeNegocioException("Estilo artístico informado não existe.");

        var item = ItemPortfolio.Criar(
            tatuadorId: perfil.Id,
            estiloId: request.EstiloId,
            titulo: request.Titulo,
            urlImagem: request.UrlImagem,
            cicatrizada: request.Cicatrizada,
            ehFlash: request.EhFlash,
            precoFlash: request.PrecoFlash,
            tamanhoCm: request.TamanhoCm,
            disponivelReserva: request.DisponivelReserva);

        await _portfolioRepository.AdicionarAsync(item, cancellationToken);

        return Mapear(item, estilo.Nome);
    }

    public async Task<IReadOnlyList<ItemPortfolioResponse>> ListarPorTatuadorAsync(
        Guid tatuadorId,
        bool? apenasCicatrizadas = null,
        bool? apenasFlashes = null,
        Guid? estiloId = null,
        CancellationToken cancellationToken = default)
    {
        var itens = await _portfolioRepository.ListarPorTatuadorIdAsync(
            tatuadorId,
            apenasCicatrizadas,
            apenasFlashes,
            estiloId,
            cancellationToken);

        return itens
            .Select(i => Mapear(i, i.Estilo?.Nome ?? string.Empty))
            .ToList();
    }

    public async Task RemoverAsync(Guid usuarioId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Perfil de tatuador não encontrado.");

        var item = await _portfolioRepository.ObterPorIdAsync(itemId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Item de portfólio não encontrado.");

        if (item.TatuadorId != perfil.Id)
            throw new NaoAutorizadoException("Você não tem permissão para remover este item do portfólio.");

        await _portfolioRepository.RemoverAsync(item, cancellationToken);
    }

    private static ItemPortfolioResponse Mapear(ItemPortfolio item, string estiloNome) =>
        new(
            item.Id,
            item.TatuadorId,
            item.EstiloId,
            estiloNome,
            item.Titulo,
            item.UrlImagem,
            item.Cicatrizada,
            item.EhFlash,
            item.PrecoFlash,
            item.TamanhoCm,
            item.DisponivelReserva,
            item.CriadoEm);
}
