using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.GestionUnivers.Commands.CreateUnivers;
using Application.Features.GestionUnivers.Commands.DeleteUnivers;
using Application.Features.GestionUnivers.Commands.UpdateUnivers;
using Application.Features.GestionUnivers.Queries.GetUnivers;
using Application.Features.GestionUnivers.Queries.GetMesUnivers;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/univers")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class UniversController(IDispatcher dispatcher) : ControllerBase
{
    // Univers de l'utilisateur connecté
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UniversDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMesUnivers(CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new GetMesUniversQuery(), cancellationToken));

    [HttpGet("{id}")]
    [ProducesResponseType<UniversDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUnivers(string id, CancellationToken cancellationToken)
    {
        var univers = await dispatcher.Send(new GetUniversQuery(id), cancellationToken);

        return univers is null ? NotFound() : Ok(univers);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<UniversDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateUnivers(CreateUniversRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateUniversCommand(
            request.Nom,
            request.DescriptionSuccincte,
            request.DescriptionDetaillee,
            request.IdsFiches);

        var univers = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetUnivers), new { id = univers.Id }, univers);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<UniversDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUnivers(
        string id, UpdateUniversRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateUniversCommand(
            id,
            request.Nom,
            request.DescriptionSuccincte,
            request.DescriptionDetaillee,
            request.IdsFiches);

        var univers = await dispatcher.Send(command, cancellationToken);

        return univers is null ? NotFound() : Ok(univers);
    }

    // ?supprimerFiches=true : supprime aussi les fiches qui ne sont dans aucun autre univers actif
    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteUnivers(
        string id, [FromQuery] bool supprimerFiches, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteUniversCommand(id, supprimerFiches), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
