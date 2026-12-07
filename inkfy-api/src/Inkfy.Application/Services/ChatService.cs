using Inkfy.Application.DTOs.Chat;
using Inkfy.Application.Interfaces;
using Inkfy.Domain.Entities;
using Inkfy.Domain.Enums;
using Inkfy.Domain.Exceptions;

namespace Inkfy.Application.Services;

public sealed class ChatService : IChatService
{
    private readonly IChatRepository _chatRepository;
    private readonly ITatuadorRepository _tatuadorRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public ChatService(
        IChatRepository chatRepository,
        ITatuadorRepository tatuadorRepository,
        IUsuarioRepository usuarioRepository)
    {
        _chatRepository = chatRepository;
        _tatuadorRepository = tatuadorRepository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ConversaResponse> IniciarOuObterConversaAsync(
        Guid clienteId,
        Guid tatuadorId,
        CancellationToken cancellationToken = default)
    {
        var tatuador = await _tatuadorRepository.ObterPorIdAsync(tatuadorId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Tatuador não encontrado.");

        if (tatuador.UsuarioId == clienteId)
            throw new RegraDeNegocioException("Você não pode iniciar uma conversa consigo mesmo.");

        var existente = await _chatRepository.ObterConversaAsync(clienteId, tatuadorId, cancellationToken);
        if (existente is not null)
            return MapearConversa(existente);

        var cliente = await _usuarioRepository.ObterPorIdAsync(clienteId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Usuário cliente não encontrado.");

        var agora = DateTime.UtcNow;
        var nova = new ConversaChat
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            TatuadorId = tatuadorId,
            CriadoEm = agora,
            AtualizadoEm = agora
        };

        var salva = await _chatRepository.CriarConversaAsync(nova, cancellationToken);
        return new ConversaResponse(
            salva.Id,
            cliente.Id,
            cliente.Nome,
            tatuador.Id,
            tatuador.NomeArtistico,
            salva.CriadoEm,
            salva.AtualizadoEm);
    }

    public async Task<IReadOnlyList<ConversaResponse>> ListarMinhasConversasAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var conversas = await _chatRepository.ListarConversasDoUsuarioAsync(usuarioId, cancellationToken);
        return conversas.Select(MapearConversa).ToList();
    }

    public async Task<IReadOnlyList<MensagemResponse>> ListarMensagensAsync(
        Guid usuarioId,
        Guid conversaId,
        CancellationToken cancellationToken = default)
    {
        var conversa = await _chatRepository.ObterConversaPorIdAsync(conversaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Conversa não encontrada.");

        ValidarParticipante(conversa, usuarioId);

        var mensagens = await _chatRepository.ListarMensagensAsync(conversaId, cancellationToken);
        return mensagens.Select(MapearMensagem).ToList();
    }

    public async Task<MensagemResponse> EnviarMensagemAsync(
        Guid usuarioId,
        Guid conversaId,
        EnviarMensagemRequest request,
        CancellationToken cancellationToken = default)
    {
        var conversa = await _chatRepository.ObterConversaPorIdAsync(conversaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Conversa não encontrada.");

        ValidarParticipante(conversa, usuarioId);

        decimal? valorSinalProposta = null;

        switch (request.TipoMensagem)
        {
            case TipoMensagem.TEXTO:
                if (string.IsNullOrWhiteSpace(request.Conteudo))
                    throw new RegraDeNegocioException("O conteúdo da mensagem de texto é obrigatório.");
                break;

            case TipoMensagem.IMAGEM:
                if (string.IsNullOrWhiteSpace(request.UrlAnexo))
                    throw new RegraDeNegocioException("A URL da imagem de referência é obrigatória.");
                break;

            case TipoMensagem.PROPOSTA_ORCAMENTO:
                if (conversa.Tatuador.UsuarioId != usuarioId)
                    throw new NaoAutorizadoException("Apenas o tatuador pode enviar propostas formais de orçamento.");

                if (!request.ValorTotalProposta.HasValue || request.ValorTotalProposta.Value <= 0)
                    throw new RegraDeNegocioException("Informe um valor total válido para a proposta.");

                if (!request.DataSugerida.HasValue || request.DataSugerida.Value <= DateTime.UtcNow)
                    throw new RegraDeNegocioException("Informe uma data futura para a proposta.");

                if (!request.DuracaoMinutos.HasValue || request.DuracaoMinutos.Value <= 0)
                    throw new RegraDeNegocioException("Informe a duração estimada da sessão em minutos.");

                valorSinalProposta = conversa.Tatuador.CalcularValorSinal(request.ValorTotalProposta.Value);
                break;
        }

        var agora = DateTime.UtcNow;
        var mensagem = new MensagemChat
        {
            Id = Guid.NewGuid(),
            ConversaId = conversa.Id,
            RemetenteId = usuarioId,
            TipoMensagem = request.TipoMensagem,
            Conteudo = request.Conteudo?.Trim(),
            UrlAnexo = request.UrlAnexo?.Trim(),
            ValorTotalProposta = request.ValorTotalProposta,
            ValorSinalProposta = valorSinalProposta,
            DataSugerida = request.DataSugerida,
            DuracaoMinutos = request.DuracaoMinutos,
            Lida = false,
            EnviadaEm = agora
        };

        conversa.AtualizadoEm = agora;
        await _chatRepository.AdicionarMensagemAsync(mensagem, conversa, cancellationToken);

        return MapearMensagem(mensagem);
    }

    private static void ValidarParticipante(ConversaChat conversa, Guid usuarioId)
    {
        var ehCliente = conversa.ClienteId == usuarioId;
        var ehTatuador = conversa.Tatuador?.UsuarioId == usuarioId;

        if (!ehCliente && !ehTatuador)
            throw new NaoAutorizadoException("Você não participa desta conversa.");
    }

    private static ConversaResponse MapearConversa(ConversaChat c) =>
        new(
            c.Id,
            c.ClienteId,
            c.Cliente?.Nome ?? string.Empty,
            c.TatuadorId,
            c.Tatuador?.NomeArtistico ?? string.Empty,
            c.CriadoEm,
            c.AtualizadoEm);

    private static MensagemResponse MapearMensagem(MensagemChat m) =>
        new(
            m.Id,
            m.ConversaId,
            m.RemetenteId,
            m.TipoMensagem,
            m.Conteudo,
            m.UrlAnexo,
            m.ValorTotalProposta,
            m.ValorSinalProposta,
            m.DataSugerida,
            m.DuracaoMinutos,
            m.Lida,
            m.EnviadaEm);
}
