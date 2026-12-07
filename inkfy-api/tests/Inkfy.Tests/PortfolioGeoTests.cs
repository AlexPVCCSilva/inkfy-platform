using Inkfy.Application.DTOs.Portfolio;
using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Inkfy.Application.Services;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Xunit;

namespace Inkfy.Tests;

public sealed class PortfolioGeoTests
{
    [Fact]
    public void ItemPortfolio_FlashSemPreco_DeveLancarRegraDeNegocioException()
    {
        Assert.Throws<RegraDeNegocioException>(() =>
            ItemPortfolio.Criar(
                tatuadorId: Guid.NewGuid(),
                estiloId: Guid.NewGuid(),
                titulo: "Flash Adaga",
                urlImagem: "https://res.cloudinary.com/demo/image/upload/sample.jpg",
                cicatrizada: false,
                ehFlash: true,
                precoFlash: null));
    }

    [Fact]
    public void ItemPortfolio_FlashValido_DeveFicarDisponivelParaReserva()
    {
        var item = ItemPortfolio.Criar(
            tatuadorId: Guid.NewGuid(),
            estiloId: Guid.NewGuid(),
            titulo: "Ramo Botânico",
            urlImagem: "https://res.cloudinary.com/demo/image/upload/sample.jpg",
            cicatrizada: false,
            ehFlash: true,
            precoFlash: 350.00m,
            tamanhoCm: 12.0m);

        Assert.True(item.EhFlash);
        Assert.True(item.DisponivelReserva);
        Assert.Equal(350.00m, item.PrecoFlash);
    }

    [Fact]
    public async Task PortfolioService_OutroTatuadorRemovendoItem_DeveLancarNaoAutorizadoException()
    {
        var usuarioDono = Usuario.Criar("Dono", "dono@inkfy.dev", "hash", new DateOnly(1995, 1, 1), TipoUsuario.TATUADOR, true);
        var usuarioIntruso = Usuario.Criar("Intruso", "intruso@inkfy.dev", "hash", new DateOnly(1995, 1, 1), TipoUsuario.TATUADOR, true);

        var perfilDono = PerfilTatuador.Criar(usuarioDono.Id, "Dono Ink", "BH", -19.93m, -43.93m);
        var perfilIntruso = PerfilTatuador.Criar(usuarioIntruso.Id, "Intruso Ink", "BH", -19.93m, -43.93m);
        var estilo = new Estilo { Id = Guid.NewGuid(), Nome = "Fineline" };

        var portfolioRepo = new InMemoryPortfolioRepository();
        var service = new PortfolioService(
            new SimpleTatuadorRepo(perfilDono, perfilIntruso),
            new SimpleEstiloRepo(estilo),
            portfolioRepo);

        var criado = await service.AdicionarAsync(usuarioDono.Id, new CriarItemPortfolioRequest(
            EstiloId: estilo.Id,
            Titulo: "Tatuagem Cicatrizada",
            UrlImagem: "https://res.cloudinary.com/demo/image/upload/sample.jpg",
            Cicatrizada: true,
            EhFlash: false,
            PrecoFlash: null,
            TamanhoCm: 15m,
            DisponivelReserva: false));

        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            service.RemoverAsync(usuarioIntruso.Id, criado.Id));
    }

    [Fact]
    public async Task TatuadorService_ExplorarComRaioInvalido_DeveLancarRegraDeNegocioException()
    {
        var service = new TatuadorService(
            new EmptyUsuarioRepo(),
            new SimpleTatuadorRepo(),
            new SimpleEstiloRepo());

        await Assert.ThrowsAsync<RegraDeNegocioException>(() =>
            service.ExplorarAsync(new ExplorarTatuadoresQuery(-19.93m, -43.93m, RaioKm: 0)));

        await Assert.ThrowsAsync<RegraDeNegocioException>(() =>
            service.ExplorarAsync(new ExplorarTatuadoresQuery(-19.93m, -43.93m, RaioKm: 500)));
    }

    private sealed class EmptyUsuarioRepo : IUsuarioRepository
    {
        public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Usuario?>(null);
        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default) => Task.FromResult<Usuario?>(null);
        public Task<bool> EmailExisteAsync(string email, CancellationToken ct = default) => Task.FromResult(false);
        public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class SimpleEstiloRepo : IEstiloRepository
    {
        private readonly IReadOnlyList<Estilo> _items;
        public SimpleEstiloRepo(params Estilo[] items) => _items = items;
        public Task<IReadOnlyList<Estilo>> ListarTodosAsync(CancellationToken ct = default) => Task.FromResult(_items);
    }

    private sealed class SimpleTatuadorRepo : ITatuadorRepository
    {
        private readonly List<PerfilTatuador> _items;
        public SimpleTatuadorRepo(params PerfilTatuador[] items) => _items = items.ToList();
        public Task<PerfilTatuador?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(p => p.Id == id));
        public Task<PerfilTatuador?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(p => p.UsuarioId == usuarioId));
        public Task SalvarPerfilComEstilosAsync(PerfilTatuador perfil, bool ehNovo, IReadOnlyCollection<Guid> estiloIds, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(ExplorarTatuadoresQuery query, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TatuadorExplorarResponse>>(Array.Empty<TatuadorExplorarResponse>());
    }

    private sealed class InMemoryPortfolioRepository : IPortfolioRepository
    {
        private readonly List<ItemPortfolio> _items = new();
        public Task<IReadOnlyList<ItemPortfolio>> ListarPorTatuadorIdAsync(Guid tatuadorId, bool? apenasCicatrizadas = null, bool? apenasFlashes = null, Guid? estiloId = null, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ItemPortfolio>>(_items.Where(i => i.TatuadorId == tatuadorId).ToList());
        public Task<ItemPortfolio?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(i => i.Id == id));
        public Task AdicionarAsync(ItemPortfolio item, CancellationToken ct = default) { _items.Add(item); return Task.CompletedTask; }
        public Task RemoverAsync(ItemPortfolio item, CancellationToken ct = default) { _items.Remove(item); return Task.CompletedTask; }
    }
}
