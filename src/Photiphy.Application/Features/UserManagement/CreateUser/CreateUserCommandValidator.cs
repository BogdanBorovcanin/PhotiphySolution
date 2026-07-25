using FluentValidation;

namespace Photiphy.Application.Features.UserManagement.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
