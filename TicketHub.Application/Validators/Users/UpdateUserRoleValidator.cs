using FluentValidation;
using TicketHub.Application.DTOs.Users;
using TicketHub.Domain.Constants;

namespace TicketHub.Application.Validators.Users;

public class UpdateUserRoleValidator
    : AbstractValidator<UpdateUserRoleDto>
{
    public UpdateUserRoleValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty()
            .WithMessage("Role is required.")
            .Must(role =>
                role == AppRoles.Employee ||
                role == AppRoles.Agent)
            .WithMessage("Invalid role. Allowed roles are Employee and Agent.");
    }
}