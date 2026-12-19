using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.RolePermissions.Commands.UpdateRolePermissions;
using Application.Features.RolePermissions.Queries.GetRolesWithPermissions;
using Application.Features.Users.Queries.GetRoles;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
public sealed class RoleController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await dispatcher.Send(new GetAllRolesQuery(), ct));

    [HttpGet("permissions")]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<RoleDto[]>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMatrice(CancellationToken ct)
    => Ok(await dispatcher.Send(new GetRolesWithPermissionsQuery(), ct));

    public sealed record UpdateRolePermissionsRequest(string[] Permissions);

    [HttpPut("{id:int}/permissions")]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<RoleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePermissions(int id, UpdateRolePermissionsRequest body, CancellationToken ct)
    {
        var r = await dispatcher.Send(new UpdateRolePermissionsCommand(id, body.Permissions), ct);
        return r.Status switch
        {
            UpdateRolePermissionsStatus.Ok => Ok(r.Role),
            UpdateRolePermissionsStatus.Introuvable => NotFound(),
            _ => Problem(r.Erreur, statusCode: StatusCodes.Status400BadRequest),
        };
    }
}