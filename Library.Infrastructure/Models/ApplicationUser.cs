using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? LibraryCardNumber { get; set; }
}
