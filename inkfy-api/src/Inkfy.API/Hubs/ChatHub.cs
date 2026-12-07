using System.Security.Claims;
using Inkfy.Application.DTOs.Chat;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Inkfy.API.Hubs;

[Authorize]
public sealed class ChatHub : Hub
{
    private readonly IChatService _chatService;

    public ChatHub(IChatService chatService)
    {
        _chatService = chatService;
    }

    public static string NomeGrupoConversa(Guid conversaId) => $"conversa:{conversaId}";

    public async Task EntrarNaConversa(Guid conversaId)
    {
        var usuarioId = ObterUsuarioId();
        // Valida se o usuário é participante antes de entrar no grupo
        await _chatService.ListarMensagensAsync(usuarioId, conversaId, Context.ConnectionAborted);
        await Groups.AddToGroupAsync(Context.ConnectionId, NomeGrupoConversa(conversaId));
    }

    public async Task SairDaConversa(Guid conversaId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, NomeGrupoConversa(conversaId));
    }

    public async Task EnviarMensagem(Guid conversaId, EnviarMensagemRequest request)
    {
        var usuarioId = ObterUsuarioId();
        var mensagem = await _chatService.EnviarMensagemAsync(usuarioId, conversaId, request, Context.ConnectionAborted);

        await Clients.Group(NomeGrupoConversa(conversaId))
            .SendAsync("NovaMensagem", mensagem, Context.ConnectionAborted);
    }

    private Guid ObterUsuarioId()
    {
        var claim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(claim, out var id))
            throw new HubException("Usuário não autenticado.");

        return id;
    }
}
