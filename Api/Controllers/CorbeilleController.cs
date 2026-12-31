using Application.Common.Messaging;
using Application.Features.Corbeille.Commands.RestaurerElement;
using Application.Features.Corbeille.Queries.GetCorbeille;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

// Pas de Policy : CORBEILLE_RESTAURER ou SCENE_GERER_TOUTES, vérifié par ControleAcces dans les handlers
[ApiController]
[Route("api/corbeille")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class CorbeilleController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ElementCorbeilleDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCorbeille(CancellationToken cancellationToken) =>
        Ok(await dispatcher.Send(new GetCorbeilleQuery(), cancellationToken));

    // type : OEUVRE, CHAPITRE, SCENE, UNIVERS ou FICHE
    [HttpPost("{type}/{id}/restaurer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restaurer(string type, string id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Send(
            new RestaurerElementCommand(type.ToUpperInvariant(), id), cancellationToken);

        return result.Status switch
        {
            RestaurerElementStatus.Ok => NoContent(),
            RestaurerElementStatus.Introuvable => NotFound(),
            _ => Problem(result.Erreur, statusCode: StatusCodes.Status409Conflict),
        };
    }
}
