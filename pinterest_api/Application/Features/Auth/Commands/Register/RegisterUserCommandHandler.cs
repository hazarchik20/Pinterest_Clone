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

namespace Application.Features.Auth.Commands.Register
{


    public sealed class RegisterCommandHandler
    : IRequestHandler<RegisterUserCommand, Result<AuthResultDto>>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokens;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(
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
            RegisterUserCommand request,
            CancellationToken cancellationToken)
        {
            if (await _users.ExistsByEmailAsync(
                request.Email, cancellationToken))
            {
                return Result<AuthResultDto>.Failure(
                    Error.Conflict(
                        "Auth.EmailAlreadyExists",
                        "Користувач із такою електронною поштою вже існує."));
            }

            if (await _users.ExistsByUserNameAsync(
                request.UserName, cancellationToken))
            {
                return Result<AuthResultDto>.Failure(
                    Error.Conflict(
                        "Auth.UserNameAlreadyExists",
                        "Це ім'я користувача вже зайняте."));
            }

            var now = DateTime.UtcNow;
            var userId = Guid.NewGuid();

            var user = new User
            {
                Id = userId,
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = _passwordHasher.Hash(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedAt = now,

                Security = new UserSecurity
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    EmailConfirmed = false,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LastLoginAt = now,
                    PasswordChangedAt = now
                }
            };

            await _users.AddAsync(user, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var token = _tokens.GenerateAccessToken(user.Id, user.Email);

            return Result<AuthResultDto>.Success(
                new AuthResultDto(user.Id, token));
        }
    }

}
