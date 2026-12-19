using Application.Common.Messaging;
using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Queries.GetRolesWithPermissions;

public sealed record GetRolesWithPermissionsQuery() : IRequest<RoleDto[]>;
