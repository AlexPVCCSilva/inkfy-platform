using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Inkfy.Application.Services;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;
using Xunit;

namespace Inkfy.Tests;

public sealed class TatuadorAgendaTests
{
    [Fact]
    public void Disponibilidade_SemDiaNemData_DeveLancarRegraDeNegocioException()
    {
        Assert.Throws<RegraDeNegocioException>(() =>
            DisponibilidadeAgenda.Criar(
                Guid.NewGuid(),
                diaSemana: null,
                dataEspecifica: null,
                horaInicio: new TimeOnly(10, 0),
                horaFim: new TimeOnly(18, 0)));
    }

    [Fact]
    public void Disponibilidade_SobreposicaoMesmoDia_DeveDetectarConflito()
    {
        var tatuadorId = Guid.NewGuid();
        var faixa1 = DisponibilidadeAgenda.Criar(tatuadorId, 2, null, new TimeOnly(10, 0), new TimeOnly(14, 0));
        var faixaConflitante = DisponibilidadeAgenda.Criar(tatuadorId, 2, null, new TimeOnly(13, 0), new TimeOnly(17, 0));
        var faixaAdjacente = DisponibilidadeAgenda.Criar(tatuadorId, 2, null, new TimeOnly(14, 0), new TimeOnly(18, 0));

        Assert.True(faixa1.ConflitaCom(faixaConflitante));
        Assert.False(faixa1.ConflitaCom(faixaAdjacente));
    }

    [Fact]
    public async Task TatuadorService_UsuarioCliente_DeveBloquearCriacaoDePerfil()
    {
        var cliente = Usuario.Criar("Cliente", "cliente@inkfy.dev", "hash", new DateOnly(1998, 5, 10), TipoUsuario.CLIENTE, true);
        var estiloId = Guid.NewGuid();

        var service = new TatuadorService(
            new FakeUsuarioRepository(cliente),
            new FakeTatuadorRepository(),
            new FakeEstiloRepository(new Estilo { Id = estiloId, Nome = "Fineline" }));

        var request = new CriarAtualizarPerfilTatuadorRequest(
            NomeArtistico: "Teste Ink",
            Bio: null,
            NomeEstudio: null,
            EnderecoCompleto: "BH - MG",
            Latitude: -19.93m,
            Longitude: -43.93m,
            TipoSinal: TipoSinal.PERCENTUAL,
            ValorSinal: 30m,
            PrazoCancelamentoHoras: 48,
            ChavePix: "pix@inkfy.dev",
            EstiloIds: new[] { estiloId });

        await Assert.ThrowsAsync<RegraDeNegocioException>(() =>
            service.CriarOuAtualizarMeuPerfilAsync(cliente.Id, request));
    }

    [Fact]
    public async Task TatuadorService_CriarEAtualizarPerfil_DevePersistirEManterId()
    {
        var usuario = Usuario.Criar("Marina", "marina@inkfy.dev", "hash", new DateOnly(1995, 9, 20), TipoUsuario.AMBOS, true);
        var estilo1 = new Estilo { Id = Guid.NewGuid(), Nome = "Fineline" };
        var estilo2 = new Estilo { Id = Guid.NewGuid(), Nome = "Blackwork" };

        var repo = new FakeTatuadorRepository();
        var service = new TatuadorService(
            new FakeUsuarioRepository(usuario),
            repo,
            new FakeEstiloRepository(estilo1, estilo2));

        var criado = await service.CriarOuAtualizarMeuPerfilAsync(usuario.Id, new CriarAtualizarPerfilTatuadorRequest(
            "Marina Ink", "Bio", "Savassi Ink", "Av. Getúlio Vargas, 1200", -19.9375m, -43.9347m,
            TipoSinal.PERCENTUAL, 30m, 48, "marina@inkfy.dev", new[] { estilo1.Id }));

        var atualizado = await service.CriarOuAtualizarMeuPerfilAsync(usuario.Id, new CriarAtualizarPerfilTatuadorRequest(
            "Marina Tattoo", "Nova bio", "Savassi Ink", "Av. Getúlio Vargas, 1200", -19.9375m, -43.9347m,
            TipoSinal.FIXO, 120m, 48, "marina@inkfy.dev", new[] { estilo1.Id, estilo2.Id }));

        Assert.Equal(criado.Id, atualizado.Id);
        Assert.Equal("Marina Tattoo", atualizado.NomeArtistico);
        Assert.Equal(TipoSinal.FIXO, atualizado.TipoSinal);
        Assert.Equal(2, atualizado.Estilos.Count);
    }

    [Fact]
    public async Task DisponibilidadeService_HorarioConflitante_DeveLancarConflitoException()
    {
        var usuario = Usuario.Criar("Marina", "marina@inkfy.dev", "hash", new DateOnly(1995, 9, 20), TipoUsuario.TATUADOR, true);
        var perfil = PerfilTatuador.Criar(usuario.Id, "Marina Ink", "BH", -19.93m, -43.93m);
        var tatuadorRepo = new FakeTatuadorRepository(perfil);
        var dispRepo = new FakeDisponibilidadeRepository();
        var service = new DisponibilidadeService(tatuadorRepo, dispRepo);

        await service.AdicionarAsync(usuario.Id, new CriarDisponibilidadeRequest(
            DiaSemana: 3, DataEspecifica: null, new TimeOnly(10, 0), new TimeOnly(15, 0), false, null));

        await Assert.ThrowsAsync<ConflitoException>(() =>
            service.AdicionarAsync(usuario.Id, new CriarDisponibilidadeRequest(
                DiaSemana: 3, DataEspecifica: null, new TimeOnly(14, 0), new TimeOnly(18, 0), false, null)));
    }

    private sealed class FakeUsuarioRepository : IUsuarioRepository
    {
        private readonly List<Usuario> _items;
        public FakeUsuarioRepository(params Usuario[] items) => _items = items.ToList();
        public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(u => u.Id == id));
        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(u => u.Email == email));
        public Task<bool> EmailExisteAsync(string email, CancellationToken ct = default) => Task.FromResult(_items.Any(u => u.Email == email));
        public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default) { _items.Add(usuario); return Task.CompletedTask; }
    }

    private sealed class FakeEstiloRepository : IEstiloRepository
    {
        private readonly IReadOnlyList<Estilo> _items;
        public FakeEstiloRepository(params Estilo[] items) => _items = items;
        public Task<IReadOnlyList<Estilo>> ListarTodosAsync(CancellationToken ct = default) => Task.FromResult(_items);
    }

    private sealed class FakeTatuadorRepository : ITatuadorRepository
    {
        private readonly List<PerfilTatuador> _items;
        public FakeTatuadorRepository(params PerfilTatuador[] items) => _items = items.ToList();
        public Task<PerfilTatuador?> ObterPorIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(p => p.Id == id));
        public Task<PerfilTatuador?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken ct = default) => Task.FromResult(_items.FirstOrDefault(p => p.UsuarioId == usuarioId));
        public Task SalvarPerfilComEstilosAsync(PerfilTatuador perfil, bool ehNovo, IReadOnlyCollection<Guid> estiloIds, CancellationToken ct = default)
        {
            if (ehNovo) _items.Add(perfil);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(ExplorarTatuadoresQuery query, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TatuadorExplorarResponse>>(Array.Empty<TatuadorExplorarResponse>());
    }

    private sealed class FakeDisponibilidadeRepository : IDisponibilidadeRepository
    {
        private readonly List<DisponibilidadeAgenda> _items = new();
        public Task<IReadOnlyList<DisponibilidadeAgenda>> ListarPorTatuadorIdAsync(Guid tatuadorId, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<DisponibilidadeAgenda>>(_items.Where(d => d.TatuadorId == tatuadorId).ToList());
        public Task<DisponibilidadeAgenda?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
            Task.FromResult(_items.FirstOrDefault(d => d.Id == id));
        public Task AdicionarAsync(DisponibilidadeAgenda d, CancellationToken ct = default) { _items.Add(d); return Task.CompletedTask; }
        public Task RemoverAsync(DisponibilidadeAgenda d, CancellationToken ct = default) { _items.Remove(d); return Task.CompletedTask; }
    }
}
