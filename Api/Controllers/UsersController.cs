using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Users.Commands.DeleteUser;
using Application.Features.Users.Commands.DeleteUsers;
using Application.Features.Users.Commands.UpdateUser;
using Application.Features.Users.Commands.UpdateUserRoles;
using Application.Features.Users.Queries.GetUser;
using Application.Features.Users.Queries.GetUserRoles;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(IDispatcher dispatcher) : ControllerBase
{
    private bool EstSoiOuAdmin(string id) =>
    User.FindFirstValue("sub") == id || User.HasClaim("permission", Permissions.UtilisateurGerer);


    [HttpGet("{id}")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser(string id, CancellationToken cancellationToken)
    {
        if (!EstSoiOuAdmin(id)) return Forbid();
        var user = await dispatcher.Send(new GetUserQuery(id), cancellationToken);

        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet]
    [ProducesResponseType<UserDto[]>(StatusCodes.Status200OK)]
    [Authorize(Policy = Permissions.UtilisateurGerer)]
    public async Task<IActionResult> GetAllActiveUsers(CancellationToken cancellationToken)
    => Ok(await dispatcher.Send(new GetAllActiveUsersQuery(), cancellationToken));

    [HttpGet("all")]
    [Authorize(Policy = Permissions.UtilisateurGerer)]
    [ProducesResponseType<UserDto[]>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
        => Ok(await dispatcher.Send(new GetAllUsersQuery(), cancellationToken));

    public sealed record UpdateUserRequest(string Nom, string Prenom, string Email, bool? EstActif, bool? EstSuspendu);
    [HttpPut("{id}")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateUser(string id, UpdateUserRequest body, CancellationToken cancellationToken)
    {
        if (!EstSoiOuAdmin(id)) return Forbid();

        var admin = User.HasClaim("permission", Permissions.UtilisateurGerer);
        var r = await dispatcher.Send(
            new UpdateUserCommand(id, body.Nom, body.Prenom, body.Email,
                admin ? body.EstActif : null, admin ? body.EstSuspendu : null), cancellationToken);

        return r.Status switch
        {
            UpdateUserStatus.Ok => Ok(r.User),
            UpdateUserStatus.Introuvable => NotFound(),
            UpdateUserStatus.EmailPris => Problem(r.Erreur, statusCode: StatusCodes.Status409Conflict),
            _ => Problem(r.Erreur, statusCode: StatusCodes.Status400BadRequest),
        };
    }

    public sealed record CreateUserRequest(string Nom, string Prenom, string Email, string? MotDePasseHash, string? EidIdentifiantHash);


    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(string id, CancellationToken cancellationToken)
    {
        if (!EstSoiOuAdmin(id)) return Forbid();
        var r = await dispatcher.Send(new DeleteUserCommand(id), cancellationToken);

        return r.Status switch
        {
            DeleteUserStatus.Ok => NoContent(),
            DeleteUserStatus.Introuvable => NotFound(),
            _ => Problem(r.Erreur, statusCode: StatusCodes.Status400BadRequest),
        };
    }

    public sealed record DeleteUsersRequest(string[] Ids);

    [HttpPost("supprimer")]
    [Authorize(Policy = Permissions.UtilisateurGerer)]
    [ProducesResponseType<DeleteUsersResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteUsers(DeleteUsersRequest body, CancellationToken ct)
    {
        var acteurId = User.FindFirstValue("sub");
        if (acteurId is null) return Unauthorized();
        if (body.Ids is null || body.Ids.Length == 0)
            return Problem("Aucun utilisateur sélectionné.", statusCode: StatusCodes.Status400BadRequest);
        if (body.Ids.Length > 100)
            return Problem("Maximum 100 utilisateurs à la fois.", statusCode: StatusCodes.Status400BadRequest);

        return Ok(await dispatcher.Send(new DeleteUsersCommand(acteurId, body.Ids), ct));
    }

    [HttpGet("by-email")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Policy = Permissions.UtilisateurGerer)]
    public async Task<IActionResult> GetUserByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        var user = await dispatcher.Send(new GetUserByEmailQuery(email), cancellationToken);

        return user is null ? NotFound() : Ok(user);
    }

    public sealed record UpdateUserRolesRequest(string[] Roles);

    [HttpGet("{id}/roles")]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserRoles(string id, CancellationToken ct)
    {
        var roles = await dispatcher.Send(new GetUserRolesQuery(id), ct);
        return roles is null ? NotFound() : Ok(roles);
    }

    [HttpPut("{id}/roles")]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUserRoles(string id, UpdateUserRolesRequest body, CancellationToken ct)
    {
        var acteurId = User.FindFirstValue("sub");
        if (acteurId is null) return Unauthorized();

        var r = await dispatcher.Send(new UpdateUserRolesCommand(acteurId, id, body.Roles), ct);
        return r.Status switch
        {
            UpdateUserRolesStatus.Ok => Ok(r.Roles),
            UpdateUserRolesStatus.Introuvable => NotFound(),
            _ => Problem(r.Erreur, statusCode: StatusCodes.Status400BadRequest),
        };
    }
}
