using Microsoft.EntityFrameworkCore;
using MyRazorPage.Models;

namespace MyRazorPage.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>(); // the users table

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<AppUser>().HasIndex(u => u.Email).IsUnique(); // no duplicate emails
}