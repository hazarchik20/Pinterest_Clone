using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Users.Commands.UpdateProfile
{


    public sealed class UpdateUserCommandValidator
        : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty();

            RuleFor(x => x.FirstName)
                .MaximumLength(100)
                .When(x => x.FirstName is not null);

            RuleFor(x => x.LastName)
                .MaximumLength(100)
                .When(x => x.LastName is not null);

            RuleFor(x => x.DateOfBirth)
                .Must(date => date <= DateOnly.FromDateTime(DateTime.UtcNow))
                .When(x => x.DateOfBirth.HasValue)
                .WithMessage("Дата народження не може бути в майбутньому.");
            RuleFor(x => x.Bio)
                .MaximumLength(500)
                .When(x => x.Bio is not null);
            RuleFor(x => x.AvatarUrl)
                .MaximumLength(200)
                .When(x => x.AvatarUrl is not null);
            RuleFor(x => x.IsPrivate)
                .Must(isPrivate => isPrivate == true || isPrivate == false)
                .When(x => x.IsPrivate != default(bool))
                .WithMessage("IsPrivate must be a boolean value.");


        }
    }

}
