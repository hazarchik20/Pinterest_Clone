using Aplication.Abstraction.Persistance.User;
using Application.Abstractions.Authentication;
using Application.Abstractions.Persistence;
using Application.Common.Results;
using Application.Features.Auth.DTOs;
using Domain.Entities.User;
using MediatR;

namespace Application.Features.Auth.Commands.Google;

public sealed class GoogleLoginCommandHandler
    : IRequestHandler<GoogleLoginCommand, Result<AuthResultDto>>
{
    private readonly IUserRepository _users;
    private readonly IGoogleTokenVerifier _google;
    private readonly ITokenService _tokens;
    private readonly IUnitOfWork _unitOfWork;

    public GoogleLoginCommandHandler(
        IUserRepository users,
        IGoogleTokenVerifier google,
        ITokenService tokens,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _google = google;
        _tokens = tokens;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthResultDto>> Handle(
        GoogleLoginCommand request,
        CancellationToken cancellationToken)
    {
        var googleUser = await _google.VerifyAsync(
            request.IdToken, cancellationToken);

        if (googleUser is null)
        {
            return Result<AuthResultDto>.Failure(
                Error.Unauthorized(
                    "Auth.InvalidGoogleToken",
                    "Недійсний або прострочений Google ID Token."));
        }

        var user = await _users.GetByGoogleSubjectWithSecurityAsync(
            googleUser.Subject, cancellationToken);

        var now = DateTime.UtcNow;

        if (user is null)
        {
            if (string.IsNullOrWhiteSpace(googleUser.Email) ||
                googleUser.Email.Length > 320)
            {
                return Result<AuthResultDto>.Failure(
                    Error.Unauthorized(
                        "Auth.InvalidGoogleEmail",
                        "Google не повернув коректну електронну пошту."));
            }

            // Не прив'язуємо Google автоматично до наявного акаунта.
            if (await _users.ExistsByEmailAsync(
                googleUser.Email, cancellationToken))
            {
                return Result<AuthResultDto>.Failure(
                    Error.Conflict(
                        "Auth.GoogleAccountNotLinked",
                        "Email уже використовується. Увійдіть звичайним способом."));
            }

            var displayName = string.IsNullOrWhiteSpace(googleUser.Name)
                ? googleUser.Email.Split('@')[0]
                : googleUser.Name.Trim();

            if (displayName.Length > 100)
                displayName = displayName[..100];

            // Забезпечуємо унікальність UserName.
            var baseUserName = displayName;
            var suffix = 1;

            while (await _users.ExistsByUserNameAsync(
                displayName, cancellationToken))
            {
                var suffixText = suffix++.ToString();

                displayName = baseUserName[
                    ..Math.Min(baseUserName.Length, 100 - suffixText.Length)]
                    + suffixText;
            }

            var userId = Guid.NewGuid();

            user = new User
            {
                Id = userId,
                UserName = displayName,
                Email = googleUser.Email,
                PasswordHash = null,
                GoogleSubject = googleUser.Subject,
                CreatedAt = now,

                Security = new UserSecurity
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    EmailConfirmed = false,
                    LastLoginAt = now
                }
            };

            await _users.AddAsync(user, cancellationToken);
        }
        else
        {
            if (user.IsBlocked)
            {
                return Result<AuthResultDto>.Failure(
                    Error.Forbidden(
                        "Auth.AccountBlocked",
                        "Ваш акаунт заблоковано."));
            }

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
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokens.GenerateAccessToken(
            user.Id, user.Email);

        return Result<AuthResultDto>.Success(
            new AuthResultDto(user.Id, token));
    }
}