using Application.Common.Messaging;
using Application.Features.Recherche.Queries.Rechercher;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/recherche")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class RechercheController(IDispatcher dispatcher) : ControllerBase
{
    // Oeuvres, chapitres, univers et fiches ; ?terme= obligatoire
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ResultatRechercheDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Rechercher([FromQuery] string? terme, CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new RechercherQuery(terme), cancellationToken));
}
