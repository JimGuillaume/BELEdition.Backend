using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Fiches.Commands.CreateFiche;
using Application.Features.Fiches.Commands.DeleteFiche;
using Application.Features.Fiches.Commands.UpdateFiche;
using Application.Features.Fiches.Queries.GetFiche;
using Application.Features.Fiches.Queries.GetMesFiches;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/fiche")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class FicheController(IDispatcher dispatcher) : ControllerBase
{
    // Fiches de l'utilisateur connecté ; ?type=PERSONNAGE|OBJET|LIEU|EVENEMENT facultatif
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FicheDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMesFiches([FromQuery] string? type, CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new GetMesFichesQuery(type), cancellationToken));

    [HttpGet("{id}")]
    [ProducesResponseType<FicheDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetFiche(string id, CancellationToken cancellationToken)
    {
        var fiche = await dispatcher.Send(new GetFicheQuery(id), cancellationToken);

        return fiche is null ? NotFound() : Ok(fiche);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<FicheDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateFiche(CreateFicheRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateFicheCommand(
            request.TypeFiche,
            request.Nom,
            request.DescriptionSuccincte,
            request.DescriptionDetaillee,
            request.Usage,
            request.MoyenAcces,
            request.Temporalite,
            request.Cause,
            request.Effets,
            request.IdsUnivers);

        var fiche = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetFiche), new { id = fiche.Id }, fiche);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<FicheDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateFiche(
        string id, UpdateFicheRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateFicheCommand(
            id,
            request.Nom,
            request.DescriptionSuccincte,
            request.DescriptionDetaillee,
            request.Usage,
            request.MoyenAcces,
            request.Temporalite,
            request.Cause,
            request.Effets,
            request.IdsUnivers);

        var fiche = await dispatcher.Send(command, cancellationToken);

        return fiche is null ? NotFound() : Ok(fiche);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteFiche(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteFicheCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
