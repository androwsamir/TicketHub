using FluentValidation;
using TicketHub.Application.DTOs.Tickets;

namespace TicketHub.Application.Validators.Tickets;

public class AssignTicketValidator : AbstractValidator<AssignTicketDto>
{
    public AssignTicketValidator()
    {
        RuleFor(x => x.AssignedToUserId)
            .NotEmpty()
            .WithMessage("Agent ID is required.");

        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Assignment reason cannot exceed 500 characters.");
    }
}