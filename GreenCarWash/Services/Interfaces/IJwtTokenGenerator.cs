using GreenCarWash.Models.Entities;

namespace GreenCarWash.Services.Interfaces;

public interface IJwtTokenGenerator
{
    // Returns a signed JWT string containing user claims
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
