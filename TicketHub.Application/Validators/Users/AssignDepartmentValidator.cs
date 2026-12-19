using FluentValidation;
using TicketHub.Application.DTOs.Users;

namespace TicketHub.Application.Validators.Users;

public class AssignDepartmentValidator
    : AbstractValidator<AssignDepartmentDto>
{
    public AssignDepartmentValidator()
    {
        RuleFor(x => x.DepartmentId)
            .Must(id => !id.HasValue || id.Value > 0)
            .WithMessage("Department ID must be greater than zero.");
    }
}