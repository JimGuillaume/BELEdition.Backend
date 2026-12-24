using Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Commands.UpdateRolePermissions;

public sealed record UpdateRolePermissionsCommand(int RoleId, string[] Permissions)
    : IRequest<UpdateRolePermissionsResult>;
