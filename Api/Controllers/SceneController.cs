using Application.Common.Messaging;
using Application.Features.Scenes.Commands.CreateScene;
using Application.Features.Scenes.Commands.DeleteScene;
using Application.Features.Scenes.Commands.UpdateScene;
using Application.Features.Scenes.Queries.GetScene;
using Application.Features.Scenes.Queries.GetScenesByChapitreId;
using Application.Features.Scenes.Queries.GetScenesLibres;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/scene")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class SceneController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType<SceneDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetScene(string id, CancellationToken cancellationToken)
    {
        var scene = await dispatcher.Send(new GetSceneQuery(id), cancellationToken);

        return scene is null ? NotFound() : Ok(scene);
    }

    [HttpGet("chapitre/{chapitreId}")]
    [ProducesResponseType<IReadOnlyList<SceneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetScenesByChapitreId(string chapitreId, CancellationToken cancellationToken)
    {
        var scenes = await dispatcher.Send(new GetScenesByChapitreIdQuery(chapitreId), cancellationToken);

        return scenes is null ? NotFound() : Ok(scenes);
    }

    // Scènes de l'utilisateur connecté rattachées à aucun chapitre
    [HttpGet("libres")]
    [ProducesResponseType<IReadOnlyList<SceneDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScenesLibres(CancellationToken cancellationToken)
    {
        var idAuteur = User.FindFirstValue("sub");
        if (idAuteur is null) return Unauthorized();

        return Ok(await dispatcher.Send(new GetScenesLibresQuery(idAuteur), cancellationToken));
    }

    // L'auteur est l'utilisateur connecté, jamais une valeur envoyée par le client
    [HttpPost]
    [ProducesResponseType<SceneDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateScene(CreateSceneRequest request, CancellationToken cancellationToken)
    {
        var idAuteur = User.FindFirstValue("sub");
        if (idAuteur is null) return Unauthorized();

        var command = new CreateSceneCommand(
            request.IdChapitre,
            idAuteur,
            request.IdStatut,
            request.Titre,
            request.Resume,
            request.Contenu,
            request.Ordre);

        var scene = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetScene), new { id = scene.Id }, scene);
    }

    [HttpPut("{id}")]
    [ProducesResponseType<SceneDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateScene(
        string id, UpdateSceneRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateSceneCommand(
            id,
            request.IdChapitre,
            request.IdStatut,
            request.Titre,
            request.Resume,
            request.Contenu,
            request.Ordre);

        var scene = await dispatcher.Send(command, cancellationToken);

        return scene is null ? NotFound() : Ok(scene);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteScene(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteSceneCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
