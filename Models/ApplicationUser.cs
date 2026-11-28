using Microsoft.AspNetCore.Identity;

namespace MVC_app.Models;

public class ApplicationUser : IdentityUser
{
    public List<Loan> Loans { get; set; } = new();
}
