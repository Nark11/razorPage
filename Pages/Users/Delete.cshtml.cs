using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyRazorPage.Data;
using MyRazorPage.Models;

namespace MyRazorPage.Pages.Users;

public class DeleteModel(AppDbContext db) : PageModel
{
    public AppUser Target { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id) // ask first
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        Target = user;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id) // then delete
    {
        var user = await db.Users.FindAsync(id);
        if (user is not null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }

        return RedirectToPage("Index");
    }
}