using Application.Common.Messaging;
using Application.Features.Scenes.Commands.CreateScene;
using Application.Features.Scenes.Commands.DeleteScene;
using Application.Features.Scenes.Commands.UpdateScene;
using Application.Features.Scenes.Queries.GetScene;
using Application.Features.Scenes.Queries.GetScenesByChapitreId;
using Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/scene")]
public sealed class SceneController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType<SceneDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScene(string id, CancellationToken cancellationToken)
    {
        var scene = await dispatcher.Send(new GetSceneQuery(id), cancellationToken);

        return scene is null ? NotFound() : Ok(scene);
    }

    [HttpGet("chapitre/{chapitreId}")]
    [ProducesResponseType<IReadOnlyList<SceneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScenesByChapitreId(string chapitreId, CancellationToken cancellationToken)
    {
        var scenes = await dispatcher.Send(new GetScenesByChapitreIdQuery(chapitreId), cancellationToken);

        return scenes is null ? NotFound() : Ok(scenes);
    }

    [HttpPost]
    [ProducesResponseType<SceneDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateScene(CreateSceneCommand command, CancellationToken cancellationToken)
    {
        var scene = await dispatcher.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetScene), new { id = scene.Id }, scene);
    }

    [HttpPut("{id}")]
    [ProducesResponseType<SceneDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
    public async Task<IActionResult> DeleteScene(string id, CancellationToken cancellationToken)
    {
        var deleted = await dispatcher.Send(new DeleteSceneCommand(id), cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
