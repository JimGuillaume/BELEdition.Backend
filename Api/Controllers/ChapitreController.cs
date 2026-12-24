using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Chapitres.Commands.CreateChapitre;
using Application.Features.Chapitres.Commands.DeleteChapitre;
using Application.Features.Chapitres.Commands.UpdateChapitre;
using Application.Features.Chapitres.Queries.GetChapitre;
using Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/chapitre")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class ChapitreController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetChapitre(string id, CancellationToken cancellationToken)
    {
        var chapitre = await dispatcher.Send(new GetChapitreQuery(id), cancellationToken);

        return chapitre is null ? NotFound() : Ok(chapitre);
    }

    [HttpGet("oeuvre/{oeuvreId}")]
    [ProducesResponseType<IReadOnlyList<ChapitreDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetChapitresByOeuvreId(string oeuvreId, CancellationToken cancellationToken)
    {
        var chapitres = await dispatcher.Send(new GetChapitresByOeuvreIdQuery(oeuvreId), cancellationToken);

        return chapitres is null ? NotFound() : Ok(chapitres);
    }

    // L'auteur est l'utilisateur connecté, jamais une valeur envoyée par le client
    [HttpPost]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateChapitre(CreateChapitreRequest request, CancellationToken cancellationToken)
    {
        var idAuteur = User.FindFirstValue("sub");
        if (idAuteur is null) return Unauthorized();

        var command = new CreateChapitreCommand(
            request.IdOeuvre,
            idAuteur,
            request.IdStatut,
            request.Titre,
            request.Resume,
            request.Contenu,
            request.Ordre);

        var chapitre = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetChapitre), new { id = chapitre.Id }, chapitre);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateChapitre(
        string id, UpdateChapitreRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateChapitreCommand(
            id,
            request.IdOeuvre,
            request.IdStatut,
            request.Titre,
            request.Resume,
            request.Contenu,
            request.Ordre);

        var chapitre = await dispatcher.Send(command, cancellationToken);

        return chapitre is null ? NotFound() : Ok(chapitre);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteChapitre(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteChapitreCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
