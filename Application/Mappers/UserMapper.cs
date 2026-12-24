using Application.Models;
using Domain.Entities;

namespace Application.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(this User user, string? role = null) => new(
        user.Id,
        user.Nom,
        user.Prenom,
        user.Email,
        //user.EidIdentifiantHash,
        user.MotDePasseHash is not null,
        user.EstActif,
        user.EstSuspendu,
        user.TentativesEchouees,
        user.VerrouilleJusqua,
        user.DateCreation,
        user.DateSuppression,
        role
        );

    public static IEnumerable<UserDto> ToDto(this IEnumerable<User> users)
        => users.Select(u => u.ToDto());
}
