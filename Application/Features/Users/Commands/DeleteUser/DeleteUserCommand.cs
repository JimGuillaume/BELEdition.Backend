using Application.Common.Messaging;

namespace Application.Features.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(string Id) : IRequest<DeleteUserResult>;