using System.Security.Claims;
using System.Text;
using Application.Users.RememberMe.Models;
using Domain.Entities;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Application.Users.RememberMe;

public class RememberMeCommandHandler(IUserRepository userRepository, IConfiguration configuration)
    : IRequestHandler<RememberMeCommand, TokenInfo>
{
    public async Task<TokenInfo> Handle(RememberMeCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByCodeAsync(request.Code, cancellationToken);
        if (user is null)
        {
            user = new User
            {
                Code = request.Code,
                CreatedAt = DateTime.UtcNow
            };
            await userRepository.AddAndSaveChangesAsync(user, cancellationToken);
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(configuration["JwtSecret"]!);

        var claims = new List<Claim>
        {
            new("id", user.Id.ToString()),
            new("code", user.Code)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(12), // срок жизни токена
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var jwt = tokenHandler.WriteToken(token);

        return new TokenInfo { Token = jwt };
    }
}
