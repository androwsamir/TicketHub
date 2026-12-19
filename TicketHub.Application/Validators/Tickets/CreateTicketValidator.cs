using FluentValidation;
using TicketHub.Application.DTOs.Tickets;

namespace TicketHub.Application.Validators.Tickets;

public class CreateTicketValidator : AbstractValidator<CreateTicketDto>
{
    public CreateTicketValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Ticket title is required.")
            .MaximumLength(200)
            .WithMessage("Ticket title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Ticket description is required.")
            .MaximumLength(5000)
            .WithMessage("Ticket description cannot exceed 5000 characters.");

        RuleFor(x => x.Priority)
            .IsInEnum()
            .WithMessage("Invalid ticket priority.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0)
            .WithMessage("Department ID must be greater than zero.");
    }
}