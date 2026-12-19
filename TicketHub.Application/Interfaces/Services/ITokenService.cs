namespace TicketHub.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateToken(
        string userId,
        string email,
        IList<string> roles);
}