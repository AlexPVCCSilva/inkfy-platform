using Inkfy.Application.DTOs.Auth;
using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Application.Services;

public sealed class TatuadorService : ITatuadorService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITatuadorRepository _tatuadorRepository;
    private readonly IEstiloRepository _estiloRepository;

    public TatuadorService(
        IUsuarioRepository usuarioRepository,
        ITatuadorRepository tatuadorRepository,
        IEstiloRepository estiloRepository)
    {
        _usuarioRepository = usuarioRepository;
        _tatuadorRepository = tatuadorRepository;
        _estiloRepository = estiloRepository;
    }

    public async Task<PerfilTatuadorResponse> CriarOuAtualizarMeuPerfilAsync(
        Guid usuarioId,
        CriarAtualizarPerfilTatuadorRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Usuário não encontrado.");

        if (usuario.TipoUsuario == TipoUsuario.CLIENTE)
            throw new RegraDeNegocioException("Apenas usuários com perfil TATUADOR ou AMBOS podem configurar um perfil profissional.");

        var estiloIdsDistintos = (request.EstiloIds ?? Array.Empty<Guid>()).Distinct().ToList();
        if (estiloIdsDistintos.Count == 0)
            throw new RegraDeNegocioException("Selecione ao menos um estilo artístico para o perfil profissional.");

        var estilosCadastrados = await _estiloRepository.ListarTodosAsync(cancellationToken);
        var idsValidos = estilosCadastrados.Select(e => e.Id).ToHashSet();
        if (estiloIdsDistintos.Any(id => !idsValidos.Contains(id)))
            throw new RegraDeNegocioException("Um ou mais estilos artísticos informados não existem.");

        var perfilExistente = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken);
        var ehNovo = perfilExistente is null;

        PerfilTatuador perfil;
        if (ehNovo)
        {
            perfil = PerfilTatuador.Criar(
                usuarioId: usuarioId,
                nomeArtistico: request.NomeArtistico,
                enderecoCompleto: request.EnderecoCompleto,
                latitude: request.Latitude,
                longitude: request.Longitude,
                bio: request.Bio,
                nomeEstudio: request.NomeEstudio,
                tipoSinal: request.TipoSinal,
                valorSinal: request.ValorSinal,
                prazoCancelamentoHoras: request.PrazoCancelamentoHoras,
                chavePix: request.ChavePix);
        }
        else
        {
            perfil = perfilExistente!;
            perfil.Atualizar(
                nomeArtistico: request.NomeArtistico,
                enderecoCompleto: request.EnderecoCompleto,
                latitude: request.Latitude,
                longitude: request.Longitude,
                bio: request.Bio,
                nomeEstudio: request.NomeEstudio,
                tipoSinal: request.TipoSinal,
                valorSinal: request.ValorSinal,
                prazoCancelamentoHoras: request.PrazoCancelamentoHoras,
                chavePix: request.ChavePix);
        }

        await _tatuadorRepository.SalvarPerfilComEstilosAsync(perfil, ehNovo, estiloIdsDistintos, cancellationToken);

        var estilosDoPerfil = estilosCadastrados
            .Where(e => estiloIdsDistintos.Contains(e.Id))
            .OrderBy(e => e.Nome)
            .Select(e => new EstiloResponse(e.Id, e.Nome))
            .ToList();

        return Mapear(perfil, estilosDoPerfil);
    }

    public async Task<PerfilTatuadorResponse> ObterMeuPerfilAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Perfil de tatuador ainda não configurado para este usuário.");

        return MapearComNavegacao(perfil);
    }

    public async Task<PerfilTatuadorResponse> ObterPorIdAsync(Guid tatuadorId, CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorIdAsync(tatuadorId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Perfil de tatuador não encontrado.");

        return MapearComNavegacao(perfil);
    }

    public async Task<IReadOnlyList<TatuadorExplorarResponse>> ExplorarAsync(
        ExplorarTatuadoresQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Latitude < -90m || query.Latitude > 90m)
            throw new RegraDeNegocioException("Latitude inválida. Deve estar entre -90 e 90.");

        if (query.Longitude < -180m || query.Longitude > 180m)
            throw new RegraDeNegocioException("Longitude inválida. Deve estar entre -180 e 180.");

        if (query.RaioKm <= 0 || query.RaioKm > 200)
            throw new RegraDeNegocioException("O raio de busca deve estar entre 1 e 200 km.");

        return await _tatuadorRepository.ExplorarAsync(query, cancellationToken);
    }

    private static PerfilTatuadorResponse MapearComNavegacao(PerfilTatuador perfil)
    {
        var estilos = perfil.TatuadorEstilos
            .Where(te => te.Estilo is not null)
            .Select(te => new EstiloResponse(te.Estilo.Id, te.Estilo.Nome))
            .OrderBy(e => e.Nome)
            .ToList();

        return Mapear(perfil, estilos);
    }

    private static PerfilTatuadorResponse Mapear(PerfilTatuador perfil, IReadOnlyList<EstiloResponse> estilos) =>
        new(
            perfil.Id,
            perfil.UsuarioId,
            perfil.NomeArtistico,
            perfil.Bio,
            perfil.NomeEstudio,
            perfil.EnderecoCompleto,
            perfil.Latitude,
            perfil.Longitude,
            perfil.TipoSinal,
            perfil.ValorSinal,
            perfil.PrazoCancelamentoHoras,
            perfil.ChavePix,
            perfil.NotaMedia,
            perfil.TotalAvaliacoes,
            estilos);
}

public sealed class DisponibilidadeService : IDisponibilidadeService
{
    private readonly ITatuadorRepository _tatuadorRepository;
    private readonly IDisponibilidadeRepository _disponibilidadeRepository;

    public DisponibilidadeService(
        ITatuadorRepository tatuadorRepository,
        IDisponibilidadeRepository disponibilidadeRepository)
    {
        _tatuadorRepository = tatuadorRepository;
        _disponibilidadeRepository = disponibilidadeRepository;
    }

    public async Task<DisponibilidadeResponse> AdicionarAsync(
        Guid usuarioId,
        CriarDisponibilidadeRequest request,
        CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Configure seu perfil de tatuador antes de cadastrar a agenda.");

        var nova = DisponibilidadeAgenda.Criar(
            tatuadorId: perfil.Id,
            diaSemana: request.DiaSemana,
            dataEspecifica: request.DataEspecifica,
            horaInicio: request.HoraInicio,
            horaFim: request.HoraFim,
            bloqueado: request.Bloqueado,
            motivo: request.Motivo);

        var existentes = await _disponibilidadeRepository.ListarPorTatuadorIdAsync(perfil.Id, cancellationToken);
        if (existentes.Any(e => nova.ConflitaCom(e)))
            throw new ConflitoException("Já existe uma faixa de disponibilidade ou bloqueio conflitando com este horário.");

        await _disponibilidadeRepository.AdicionarAsync(nova, cancellationToken);
        return Mapear(nova);
    }

    public async Task<IReadOnlyList<DisponibilidadeResponse>> ListarMinhaAgendaAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Perfil de tatuador não encontrado para este usuário.");

        return await ListarPorTatuadorIdAsync(perfil.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<DisponibilidadeResponse>> ListarPorTatuadorIdAsync(
        Guid tatuadorId,
        CancellationToken cancellationToken = default)
    {
        var itens = await _disponibilidadeRepository.ListarPorTatuadorIdAsync(tatuadorId, cancellationToken);
        return itens.Select(Mapear).ToList();
    }

    public async Task RemoverAsync(Guid usuarioId, Guid disponibilidadeId, CancellationToken cancellationToken = default)
    {
        var perfil = await _tatuadorRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Perfil de tatuador não encontrado.");

        var item = await _disponibilidadeRepository.ObterPorIdAsync(disponibilidadeId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Horário de disponibilidade não encontrado.");

        if (item.TatuadorId != perfil.Id)
            throw new NaoAutorizadoException("Você não tem permissão para remover este horário.");

        await _disponibilidadeRepository.RemoverAsync(item, cancellationToken);
    }

    private static DisponibilidadeResponse Mapear(DisponibilidadeAgenda d) =>
        new(d.Id, d.TatuadorId, d.DiaSemana, d.DataEspecifica, d.HoraInicio, d.HoraFim, d.Bloqueado, d.Motivo);
}
