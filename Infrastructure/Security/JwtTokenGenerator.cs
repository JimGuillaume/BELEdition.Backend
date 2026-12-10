using Application.Common.Interfaces;
using Application.Common.Security;
using Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Security;

public class JwtTokenGenerator(IOptions<JwtSettings> opt) : IJwtTokenGenerator
{
    public string Generate(User user)
    {
        var s = opt.Value;
        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(s.Key)), SecurityAlgorithms.HmacSha256);

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("Nom", user.Nom),
                    new Claim(SecurityStampClaim.Type, user.SecurityStamp)
                ]),
            Issuer = s.Issuer,
            Audience = s.Audience,
            Expires = DateTime.UtcNow.AddMinutes(s.ExpiresMinutes),
            SigningCredentials = creds
        });
    }
}