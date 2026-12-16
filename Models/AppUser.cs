using System.ComponentModel.DataAnnotations;

namespace MyRazorPage.Models;

public class AppUser 
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class UserInput // what the form sends
{
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [DataType(DataType.Password)] public string? Password { get; set; }
}