using Inkfy.Application.DTOs.Agendamentos;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/pagamentos")]
public sealed class PagamentosController : ControllerBase
{
    private readonly IAgendamentoService _agendamentoService;

    public PagamentosController(IAgendamentoService agendamentoService)
    {
        _agendamentoService = agendamentoService;
    }

    /// <summary>
    /// RF06: Webhook de confirmação de pagamento Pix/Cartão (Sandbox Mercado Pago / Asaas).
    /// </summary>
    [HttpPost("webhook")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgendamentoResponse>> ReceberWebhook(
        [FromBody] WebhookPagamentoRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _agendamentoService.ProcessarWebhookPagamentoAsync(request, cancellationToken);
        return Ok(response);
    }
}
