using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyRazorPage.Data;
using MyRazorPage.Models;

namespace MyRazorPage.Pages.Users;

public class CreateModel(AppDbContext db) : PageModel
{
    [BindProperty] public UserInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Password))
            ModelState.AddModelError("Input.Password", "Password is required");
        if (await db.Users.AnyAsync(u => u.Email == Input.Email))
            ModelState.AddModelError("Input.Email", "Email already exists");
        if (!ModelState.IsValid) return Page();

        var user = new AppUser { Name = Input.Name, Email = Input.Email };
        user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, Input.Password!);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}