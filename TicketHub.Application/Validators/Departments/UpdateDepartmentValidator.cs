using FluentValidation;
using TicketHub.Application.DTOs.Departments;

namespace TicketHub.Application.Validators.Departments;

public class UpdateDepartmentValidator
    : AbstractValidator<UpdateDepartmentDto>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Department name is required.")
            .MaximumLength(100)
            .WithMessage("Department name cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Department description cannot exceed 500 characters.");
    }
}