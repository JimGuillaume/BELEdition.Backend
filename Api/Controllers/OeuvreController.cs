using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Oeuvres.Commands.CreateOeuvre;
using Application.Features.Oeuvres.Commands.DeleteOeuvre;
using Application.Features.Oeuvres.Commands.UpdateOeuvre;
using Application.Features.Oeuvres.Queries.GetAllOeuvres;
using Application.Features.Oeuvres.Queries.GetOeuvre;
using Application.Features.Oeuvres.Queries.GetOeuvresByUserId;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/oeuvre")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class OeuvreController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OeuvreDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOeuvres(CancellationToken cancellationToken)
    {
        var oeuvres = await dispatcher.Send(new GetAllOeuvresQuery(), cancellationToken);

        return Ok(oeuvres);
    }

    [HttpGet("{id}")]
    [ProducesResponseType<OeuvreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetOeuvre(string id, CancellationToken cancellationToken)
    {
        var oeuvre = await dispatcher.Send(new GetOeuvreQuery(id), cancellationToken);

        return oeuvre is null ? NotFound() : Ok(oeuvre);
    }

    [HttpGet("user/{userId}")]
    [ProducesResponseType<IReadOnlyList<OeuvreDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetOeuvresByUserId(string userId, CancellationToken cancellationToken)
    {
        var oeuvres = await dispatcher.Send(new GetOeuvresByUserIdQuery(userId), cancellationToken);

        return Ok(oeuvres);
    }

    // L'auteur est l'utilisateur connecté, jamais une valeur envoyée par le client
    [HttpPost]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<OeuvreDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateOeuvre(CreateOeuvreRequest request, CancellationToken cancellationToken)
    {
        var idAuteur = User.FindFirstValue("sub");
        if (idAuteur is null) return Unauthorized();

        var command = new CreateOeuvreCommand(
            request.Titre,
            request.Resume,
            request.CouverturePremiere,
            request.CouvertureQuatrieme,
            idAuteur,
            request.IdType,
            request.IdStatus);

        var oeuvre = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetOeuvre), new { id = oeuvre.Id }, oeuvre);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType<OeuvreDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateOeuvre(
        string id, UpdateOeuvreRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateOeuvreCommand(
            id,
            request.Titre,
            request.Resume,
            request.CouverturePremiere,
            request.CouvertureQuatrieme);

        var oeuvre = await dispatcher.Send(command, cancellationToken);

        return oeuvre is null ? NotFound() : Ok(oeuvre);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = Permissions.OeuvreGerer)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteOeuvre(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteOeuvreCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
