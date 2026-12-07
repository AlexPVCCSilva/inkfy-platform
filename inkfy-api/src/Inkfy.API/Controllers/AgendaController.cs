using System.Security.Claims;
using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/agenda")]
public sealed class AgendaController : ControllerBase
{
    private readonly IDisponibilidadeService _disponibilidadeService;

    public AgendaController(IDisponibilidadeService disponibilidadeService)
    {
        _disponibilidadeService = disponibilidadeService;
    }

    /// <summary>
    /// RF05: Cadastra uma faixa da grade semanal (diaSemana 0..6) ou um bloqueio pontual (dataEspecifica), sem conflito de horário.
    /// </summary>
    [HttpPost("disponibilidade")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(DisponibilidadeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DisponibilidadeResponse>> AdicionarDisponibilidade(
        [FromBody] CriarDisponibilidadeRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _disponibilidadeService.AdicionarAsync(usuarioId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(ListarPorTatuador), new { tatuadorId = response.TatuadorId }, response);
    }

    /// <summary>
    /// RF05: Lista a grade semanal e bloqueios do tatuador autenticado.
    /// </summary>
    [HttpGet("minha")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(IReadOnlyList<DisponibilidadeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DisponibilidadeResponse>>> ListarMinhaAgenda(CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _disponibilidadeService.ListarMinhaAgendaAsync(usuarioId.Value, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF05: Lista a grade semanal e bloqueios públicos de um tatuador.
    /// </summary>
    [HttpGet("{tatuadorId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<DisponibilidadeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DisponibilidadeResponse>>> ListarPorTatuador(
        Guid tatuadorId,
        CancellationToken cancellationToken)
    {
        var response = await _disponibilidadeService.ListarPorTatuadorIdAsync(tatuadorId, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF05: Remove uma faixa de disponibilidade ou bloqueio do tatuador autenticado.
    /// </summary>
    [HttpDelete("disponibilidade/{id:guid}")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoverDisponibilidade(Guid id, CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        await _disponibilidadeService.RemoverAsync(usuarioId.Value, id, cancellationToken);
        return NoContent();
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
