using Application.Common.Messaging;
using Application.Features.Statistiques.Queries.GetMesStatistiques;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/statistiques")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class StatistiquesController(IDispatcher dispatcher) : ControllerBase
{
    // Totaux de l'utilisateur connecté
    [HttpGet]
    [ProducesResponseType<StatistiquesDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMesStatistiques(CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new GetMesStatistiquesQuery(), cancellationToken));
}
