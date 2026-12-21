using Application.Common.Messaging;
using Application.Features.Chapitres.Commands.CreateChapitre;
using Application.Features.Chapitres.Commands.DeleteChapitre;
using Application.Features.Chapitres.Commands.UpdateChapitre;
using Application.Features.Chapitres.Queries.GetChapitre;
using Application.Features.Chapitres.Queries.GetChapitresByOeuvreId;
using Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/chapitre")]
public sealed class ChapitreController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetChapitre(string id, CancellationToken cancellationToken)
    {
        var chapitre = await dispatcher.Send(new GetChapitreQuery(id), cancellationToken);

        return chapitre is null ? NotFound() : Ok(chapitre);
    }

    [HttpGet("oeuvre/{oeuvreId}")]
    [ProducesResponseType<IReadOnlyList<ChapitreDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetChapitresByOeuvreId(string oeuvreId, CancellationToken cancellationToken)
    {
        var chapitres = await dispatcher.Send(new GetChapitresByOeuvreIdQuery(oeuvreId), cancellationToken);

        return chapitres is null ? NotFound() : Ok(chapitres);
    }

    [HttpPost]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateChapitre(CreateChapitreCommand command, CancellationToken cancellationToken)
    {
        var chapitre = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetChapitre), new { id = chapitre.Id }, chapitre);
    }

    [HttpPut("{id}")]
    [ProducesResponseType<ChapitreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteChapitre(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteChapitreCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
