using ArchitectureClean.Domain.Entities;

namespace ArchitectureClean.Domain.Interfaces;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash);
    string GenerateJwtToken(User user);
}
