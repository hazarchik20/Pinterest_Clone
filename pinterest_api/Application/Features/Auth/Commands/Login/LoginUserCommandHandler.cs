using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplication.Abstraction.Persistance.User;
using Application.Abstractions.Authentication;
using Application.Abstractions.Persistence;
using Application.Common.Results;
using Application.Features.Auth.DTOs;
using Domain.Entities.User;
using MediatR;

namespace Application.Features.Auth.Commands.Login
{

    public sealed class LoginCommandHandler
    : IRequestHandler<LoginUserCommand, Result<AuthResultDto>>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokens;
        private readonly IUnitOfWork _unitOfWork;

        public LoginCommandHandler(
            IUserRepository users,
            IPasswordHasher passwordHasher,
            ITokenService tokens,
            IUnitOfWork unitOfWork)
        {
            _users = users;
            _passwordHasher = passwordHasher;
            _tokens = tokens;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<AuthResultDto>> Handle(
            LoginUserCommand request,
            CancellationToken cancellationToken)
        {
            var user = await _users.GetByEmailWithSecurityAsync(
                request.Email, cancellationToken);

            if (user is null ||
                string.IsNullOrWhiteSpace(user.PasswordHash) ||
                !_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                return Result<AuthResultDto>.Failure(
                    Error.Unauthorized(
                        "Auth.InvalidCredentials",
                        "Неправильна електронна пошта або пароль."));
            }

            if (user.IsBlocked)
            {
                return Result<AuthResultDto>.Failure(
                    Error.Forbidden(
                        "Auth.AccountBlocked",
                        "Ваш акаунт заблоковано."));
            }

            var now = DateTime.UtcNow;

            if (user.Security is null)
            {
                user.Security = new UserSecurity
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    LastLoginAt = now
                };
            }
            else
            {
                user.Security.LastLoginAt = now;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var token = _tokens.GenerateAccessToken(user.Id, user.Email);

            return Result<AuthResultDto>.Success(
                new AuthResultDto(user.Id, token));
        }
    }

}
