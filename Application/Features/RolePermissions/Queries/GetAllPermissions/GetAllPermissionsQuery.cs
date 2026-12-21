using Application.Common.Messaging;
using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.RolePermissions.Queries.GetAllPermissions;

public sealed record GetAllPermissionsQuery() : IRequest<PermissionDto[]>;
