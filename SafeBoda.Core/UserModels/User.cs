using Microsoft.AspNetCore.Identity;
#nullable disable

public class User: IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}