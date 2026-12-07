using System.Security.Claims;
using Inkfy.Application.DTOs.Portfolio;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/portfolio")]
public sealed class PortfolioController : ControllerBase
{
    private readonly IPortfolioService _portfolioService;

    public PortfolioController(IPortfolioService portfolioService)
    {
        _portfolioService = portfolioService;
    }

    /// <summary>
    /// RF04: Publica uma foto de portfólio (com selo de cicatrizada) ou um desenho Flash disponível para reserva.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(ItemPortfolioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ItemPortfolioResponse>> Adicionar(
        [FromBody] CriarItemPortfolioRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _portfolioService.AdicionarAsync(usuarioId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(ListarPorTatuador), new { tatuadorId = response.TatuadorId }, response);
    }

    /// <summary>
    /// RF03 / RF04: Lista o portfólio e flashes de um tatuador com filtros opcionais (cicatrizadas, flashes e estilo).
    /// </summary>
    [HttpGet("tatuador/{tatuadorId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<ItemPortfolioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ItemPortfolioResponse>>> ListarPorTatuador(
        Guid tatuadorId,
        [FromQuery] bool? apenasCicatrizadas = null,
        [FromQuery] bool? apenasFlashes = null,
        [FromQuery] Guid? estiloId = null,
        CancellationToken cancellationToken = default)
    {
        var response = await _portfolioService.ListarPorTatuadorAsync(
            tatuadorId,
            apenasCicatrizadas,
            apenasFlashes,
            estiloId,
            cancellationToken);

        return Ok(response);
    }

    /// <summary>
    /// RF04: Remove um item de portfólio ou flash do tatuador autenticado.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(Guid id, CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        await _portfolioService.RemoverAsync(usuarioId.Value, id, cancellationToken);
        return NoContent();
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
