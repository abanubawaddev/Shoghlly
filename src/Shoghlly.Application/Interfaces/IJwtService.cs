using Shoghlly.Domain.Entities.Accounts;

namespace Shoghlly.Application.Interfaces;

public interface IJwtService
{
    
    (string Token, DateTime ExpiresAt) CreateToken(User user, IEnumerable<string> roles);
}