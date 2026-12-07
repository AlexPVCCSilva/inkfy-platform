using Inkfy.Application.DTOs.Chat;
using Inkfy.Domain.Entities;

namespace Inkfy.Application.Interfaces;

public interface IChatRepository
{
    Task<ConversaChat?> ObterConversaPorIdAsync(Guid conversaId, CancellationToken cancellationToken = default);
    Task<ConversaChat?> ObterConversaAsync(Guid clienteId, Guid tatuadorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConversaChat>> ListarConversasDoUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<ConversaChat> CriarConversaAsync(ConversaChat conversa, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MensagemChat>> ListarMensagensAsync(Guid conversaId, CancellationToken cancellationToken = default);
    Task AdicionarMensagemAsync(MensagemChat mensagem, ConversaChat conversa, CancellationToken cancellationToken = default);
}

public interface IChatService
{
    Task<ConversaResponse> IniciarOuObterConversaAsync(Guid clienteId, Guid tatuadorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConversaResponse>> ListarMinhasConversasAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MensagemResponse>> ListarMensagensAsync(Guid usuarioId, Guid conversaId, CancellationToken cancellationToken = default);
    Task<MensagemResponse> EnviarMensagemAsync(Guid usuarioId, Guid conversaId, EnviarMensagemRequest request, CancellationToken cancellationToken = default);
}
