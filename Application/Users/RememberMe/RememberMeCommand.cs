using Application.Users.RememberMe.Models;
using MediatR;

namespace Application.Users.RememberMe;

public record RememberMeCommand(string Code) : IRequest<TokenInfo>;