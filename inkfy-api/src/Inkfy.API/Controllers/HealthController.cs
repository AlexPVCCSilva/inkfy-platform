using Inkfy.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace Inkfy.API.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    private readonly InkfyDbContext _dbContext;

    public HealthController(InkfyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Verifica se a API está online e conectada ao MySQL (inkfy_db).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> VerificarSaude(CancellationToken cancellationToken)
    {
        var bancoConectado = await _dbContext.Database.CanConnectAsync(cancellationToken);

        return Ok(new
        {
            status = bancoConectado ? "ok" : "degraded",
            servico = "Inkfy.API",
            bancoConectado,
            timestamp = DateTime.UtcNow
        });
    }
}
