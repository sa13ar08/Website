using Microsoft.AspNetCore.Identity;

namespace Shop.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<long>
{
    public DateTime CreatedAt { get; init; }
}
