using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Users.Commands.LoginUser;

public sealed class LoginWithEidCommandHandler(
    IEidHasher hasher, IUserRepository users, IJwtTokenGenerator jwt)
    : IRequestHandler<LoginWithEidCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginWithEidCommand request, CancellationToken ct)
    {
        var user = await users.GetByEidHashAsync(hasher.Hash(request.NumeroNational), ct);

        if (user is null) return LoginResult.NonLieEid();
        if (user.EstSuspendu) return LoginResult.Suspendu();
        if (user.VerrouilleJusqua > DateTime.UtcNow) return LoginResult.Verrouille();

        return LoginResult.Ok(jwt.Generate(user));
    }
}