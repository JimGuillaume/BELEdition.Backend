using Application.Common.Messaging;
using Application.Models;

namespace Application.Features.Users.Queries.GetPermission;

public sealed record GetAllPermissionsQuery() : IRequest<PermissionDto[]>;