using Application.Common.Messaging;

namespace Application.Features.Users.Commands.LoginUser;

public sealed record LoginWithEidCommand(string NumeroNational) : IRequest<LoginResult>;