using FluentValidation;
using TicketHub.Application.DTOs.Tickets;

namespace TicketHub.Application.Validators.Tickets;

public class CreateTicketCommentValidator
    : AbstractValidator<CreateTicketCommentDto>
{
    public CreateTicketCommentValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Comment content is required.")
            .MaximumLength(2000)
            .WithMessage("Comment cannot exceed 2000 characters.");
    }
}