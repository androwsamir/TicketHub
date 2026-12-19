using FluentValidation;
using TicketHub.Application.DTOs.Tickets;

namespace TicketHub.Application.Validators.Tickets;

public class UpdateTicketStatusValidator
    : AbstractValidator<UpdateTicketStatusDto>
{
    public UpdateTicketStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid ticket status.");
    }
}