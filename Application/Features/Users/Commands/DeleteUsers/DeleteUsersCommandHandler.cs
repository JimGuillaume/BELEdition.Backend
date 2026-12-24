using Application.Common.Interfaces;
using Application.Common.Messaging;

namespace Application.Features.Users.Commands.DeleteUsers;

public sealed class DeleteUsersCommandHandler(IUserRepository users)
    : IRequestHandler<DeleteUsersCommand, DeleteUsersResult>
{
    public async Task<DeleteUsersResult> Handle(DeleteUsersCommand request, CancellationToken ct)
    {
        var supprimes = new List<string>();
        var ignores = new List<string>();

        foreach (var id in request.Ids.Where(i => !string.IsNullOrWhiteSpace(i)).Distinct())
        {
            // Un admin ne supprime pas son propre compte depuis le back-office.
            if (id == request.ActeurId)
            {
                ignores.Add(id);
                continue;
            }

            var user = await users.GetByIdAsync(id, ct);
            if (user is null || user.DateSuppression is not null)
            {
                ignores.Add(id);
                continue;
            }

            user.Supprimer();
            await users.UpdateAsync(user, ct);
            supprimes.Add(id);
        }

        return new DeleteUsersResult([.. supprimes], [.. ignores]);
    }
}