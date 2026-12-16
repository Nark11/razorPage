using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyRazorPage.Data;
using MyRazorPage.Models;

namespace MyRazorPage.Pages.Users;

public class EditModel(AppDbContext db) : PageModel
{
    [BindProperty] public UserInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id) // fill the form
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        Input = new UserInput { Name = user.Name, Email = user.Email };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id) // save changes
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (await db.Users.AnyAsync(u => u.Email == Input.Email && u.Id != id))
            ModelState.AddModelError("Input.Email", "Email already exists");
        if (!ModelState.IsValid) return Page();

        user.Name = Input.Name;
        user.Email = Input.Email;
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}