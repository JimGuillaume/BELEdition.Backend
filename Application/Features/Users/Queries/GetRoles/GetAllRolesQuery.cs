using Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Users.Queries.GetRoles;


public sealed record GetAllRolesQuery() : IRequest<string[]>;
