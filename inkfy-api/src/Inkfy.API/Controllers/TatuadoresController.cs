using System.Security.Claims;
using Inkfy.Application.DTOs.Tatuadores;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/tatuadores")]
public sealed class TatuadoresController : ControllerBase
{
    private readonly ITatuadorService _tatuadorService;

    public TatuadoresController(ITatuadorService tatuadorService)
    {
        _tatuadorService = tatuadorService;
    }

    /// <summary>
    /// Cria ou atualiza o perfil profissional do tatuador autenticado (estilos, localização e regra de sinal).
    /// </summary>
    [HttpPut("meu-perfil")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(PerfilTatuadorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PerfilTatuadorResponse>> CriarOuAtualizarMeuPerfil(
        [FromBody] CriarAtualizarPerfilTatuadorRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _tatuadorService.CriarOuAtualizarMeuPerfilAsync(usuarioId.Value, request, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Retorna o perfil profissional do tatuador autenticado.
    /// </summary>
    [HttpGet("meu-perfil")]
    [Authorize(Roles = "TATUADOR,AMBOS")]
    [ProducesResponseType(typeof(PerfilTatuadorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PerfilTatuadorResponse>> ObterMeuPerfil(CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var response = await _tatuadorService.ObterMeuPerfilAsync(usuarioId.Value, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// RF02 / RF03: Busca geolocalizada de tatuadores por raio (km), estilos artísticos e disponibilidade de flashes.
    /// </summary>
    [HttpGet("explorar")]
    [ProducesResponseType(typeof(IReadOnlyList<TatuadorExplorarResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TatuadorExplorarResponse>>> Explorar(
        [FromQuery] decimal latitude,
        [FromQuery] decimal longitude,
        [FromQuery] double raioKm = 25,
        [FromQuery] List<Guid>? estiloIds = null,
        [FromQuery] bool apenasComFlash = false,
        CancellationToken cancellationToken = default)
    {
        var query = new ExplorarTatuadoresQuery(latitude, longitude, raioKm, estiloIds, apenasComFlash);
        var response = await _tatuadorService.ExplorarAsync(query, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Retorna os dados públicos de um tatuador por ID.
    /// </summary>
    [HttpGet("{tatuadorId:guid}")]
    [ProducesResponseType(typeof(PerfilTatuadorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PerfilTatuadorResponse>> ObterPorId(
        Guid tatuadorId,
        CancellationToken cancellationToken)
    {
        var response = await _tatuadorService.ObterPorIdAsync(tatuadorId, cancellationToken);
        return Ok(response);
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
