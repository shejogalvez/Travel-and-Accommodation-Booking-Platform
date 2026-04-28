using FluentValidation;
using Backend.Dto;

namespace Backend.Validations
{
    internal class UserValidation : AbstractValidator<RegisterDto>
    {
        public UserValidation()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Must input a valid Email address");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Your password length must be at least 8")
                .Matches(@"[A-Z]+").WithMessage("Your password must contain at least one uppercase letter")
                .Matches(@"[a-z]+").WithMessage("Your password must contain at least one lowercase letter")
                .Matches(@"[0-9]+").WithMessage("Your password must contain at least one number")
                .Matches(@"[-+_!@#$%^&*.,?]+").WithMessage("Your password must contain at least one symbol");
        }
    }
    internal class LoginValidation : AbstractValidator<LoginDto>
    {
        public LoginValidation()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}