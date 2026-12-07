using Inkfy.Application.DTOs.Auth;
using Inkfy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/estilos")]
public sealed class EstilosController : ControllerBase
{
    private readonly IEstiloRepository _estiloRepository;

    public EstilosController(IEstiloRepository estiloRepository)
    {
        _estiloRepository = estiloRepository;
    }

    /// <summary>
    /// RF03: Lista todos os estilos artísticos cadastrados no banco.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EstiloResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EstiloResponse>>> Listar(CancellationToken cancellationToken)
    {
        var estilos = await _estiloRepository.ListarTodosAsync(cancellationToken);
        var response = estilos.Select(e => new EstiloResponse(e.Id, e.Nome)).ToList();
        return Ok(response);
    }
}
