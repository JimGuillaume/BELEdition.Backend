using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Statistiques.Queries.GetMesStatistiques;
using Application.Features.Statistiques.Queries.GetStatistiquesGlobales;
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

    // Toute la plateforme : tableau de bord du back-office
    [HttpGet("admin")]
    [Authorize(Policy = Permissions.StatistiquesConsulter)]
    [ProducesResponseType<StatistiquesGlobalesDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetStatistiquesGlobales(CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new GetStatistiquesGlobalesQuery(), cancellationToken));
}
