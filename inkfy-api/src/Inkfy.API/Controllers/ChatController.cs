using System.Security.Claims;
using Inkfy.API.Hubs;
using Inkfy.Application.DTOs.Chat;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
public sealed class ChatController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatController(IChatService chatService, IHubContext<ChatHub> hubContext)
    {
        _chatService = chatService;
        _hubContext = hubContext;
    }

    /// <summary>
    /// RF08: Inicia ou recupera uma conversa 1:1 entre o cliente autenticado e um tatuador.
    /// </summary>
    [HttpPost("conversas")]
    [ProducesResponseType(typeof(ConversaResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ConversaResponse>> IniciarOuObterConversa(
        [FromBody] IniciarConversaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _chatService.IniciarOuObterConversaAsync(usuarioId.Value, request.TatuadorId, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF08: Lista todas as conversas do usuário autenticado.
    /// </summary>
    [HttpGet("conversas")]
    [ProducesResponseType(typeof(IReadOnlyList<ConversaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConversaResponse>>> ListarMinhasConversas(CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _chatService.ListarMinhasConversasAsync(usuarioId.Value, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF08: Lista o histórico de mensagens de uma conversa.
    /// </summary>
    [HttpGet("conversas/{conversaId:guid}/mensagens")]
    [ProducesResponseType(typeof(IReadOnlyList<MensagemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MensagemResponse>>> ListarMensagens(
        Guid conversaId,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _chatService.ListarMensagensAsync(usuarioId.Value, conversaId, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF08: Envia mensagem (TEXTO, IMAGEM ou PROPOSTA_ORCAMENTO) e notifica em tempo real via SignalR.
    /// </summary>
    [HttpPost("conversas/{conversaId:guid}/mensagens")]
    [ProducesResponseType(typeof(MensagemResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<MensagemResponse>> EnviarMensagem(
        Guid conversaId,
        [FromBody] EnviarMensagemRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var mensagem = await _chatService.EnviarMensagemAsync(usuarioId.Value, conversaId, request, cancellationToken);

        await _hubContext.Clients
            .Group(ChatHub.NomeGrupoConversa(conversaId))
            .SendAsync("NovaMensagem", mensagem, cancellationToken);

        return CreatedAtAction(nameof(ListarMensagens), new { conversaId }, mensagem);
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
