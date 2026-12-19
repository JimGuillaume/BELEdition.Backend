using Application.Common.Messaging;
using Application.Common.Security;
using Application.Features.Users.Queries.GetPermission;
using Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/permissions")]
[Authorize]
public sealed class PermissionController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = Permissions.RoleGerer)]
    [ProducesResponseType<PermissionDto[]>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await dispatcher.Send(new GetAllPermissionsQuery(), ct));
}