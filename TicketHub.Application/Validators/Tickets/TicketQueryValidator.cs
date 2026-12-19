using FluentValidation;
using TicketHub.Application.DTOs.Tickets;
using TicketHub.Domain.Enums;

namespace TicketHub.Application.Validators.Tickets;

public class TicketQueryValidator : AbstractValidator<TicketQueryDto>
{
    private static readonly string[] AllowedSortFields =
    {
        "CreatedAt",
        "Priority",
        "Status",
        "Title"
    };

    public TicketQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than zero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.SearchTerm)
            .MaximumLength(100)
            .WithMessage("Search term cannot exceed 100 characters.");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .WithMessage("Sort field is required.")
            .Must(sortBy => AllowedSortFields.Contains(
                sortBy,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sort field.");

        RuleFor(x => x.Status)
            .Must(status => !status.HasValue ||
                            Enum.IsDefined(typeof(TicketStatus), status.Value))
            .WithMessage("Invalid ticket status.");

        RuleFor(x => x.Priority)
            .Must(priority => !priority.HasValue ||
                              Enum.IsDefined(typeof(TicketPriority), priority.Value))
            .WithMessage("Invalid ticket priority.");

        RuleFor(x => x.DepartmentId)
            .Must(id => !id.HasValue || id.Value > 0)
            .WithMessage("Department ID must be greater than zero.");
    }
}