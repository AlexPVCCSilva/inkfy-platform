using System.Security.Claims;
using Inkfy.Application.DTOs.Agendamentos;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/agendamentos")]
[Authorize]
public sealed class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoService _agendamentoService;

    public AgendamentosController(IAgendamentoService agendamentoService)
    {
        _agendamentoService = agendamentoService;
    }

    /// <summary>
    /// RF06: Cria pré-reserva ACID com trava de 15 minutos e gera cobrança Pix (Sandbox).
    /// </summary>
    [HttpPost("pre-reserva")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgendamentoResponse>> CriarPreReserva(
        [FromBody] CriarPreReservaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _agendamentoService.CriarPreReservaAsync(usuarioId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(ListarMeus), response);
    }

    /// <summary>
    /// Lista os agendamentos do usuário autenticado (como cliente e/ou como tatuador).
    /// </summary>
    [HttpGet("meus")]
    [ProducesResponseType(typeof(IReadOnlyList<AgendamentoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AgendamentoResponse>>> ListarMeus(CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _agendamentoService.ListarMeusAsync(usuarioId.Value, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF07: Cancela um agendamento aplicando a Regra de 48h (estorno 100% >= 48h ou retenção do sinal < 48h).
    /// </summary>
    [HttpPost("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgendamentoResponse>> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _agendamentoService.CancelarAsync(usuarioId.Value, id, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF07: Marca falta (NO_SHOW), retém o sinal e credita receita automaticamente no livro-caixa do tatuador.
    /// </summary>
    [HttpPost("{id:guid}/no-show")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AgendamentoResponse>> MarcarNoShow(Guid id, CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _agendamentoService.MarcarNoShowAsync(usuarioId.Value, id, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Conclui a sessão (status CONCLUIDO) e registra a receita total no DRE de bancada do tatuador.
    /// </summary>
    [HttpPost("{id:guid}/concluir")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(AgendamentoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AgendamentoResponse>> Concluir(Guid id, CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _agendamentoService.ConcluirAsync(usuarioId.Value, id, cancellationToken);
        return Ok(response);
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
