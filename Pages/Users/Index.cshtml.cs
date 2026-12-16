using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyRazorPage.Data;
using MyRazorPage.Models;

namespace MyRazorPage.Pages.Users;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<AppUser> Users { get; set; } = [];
    public async Task OnGetAsync() => Users = await db.Users.ToListAsync();
}