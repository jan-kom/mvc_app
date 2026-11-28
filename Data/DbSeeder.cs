using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_app.Models;

namespace MVC_app.Data;

public static class DbSeeder
{
    public const string ReaderRole = "Reader";
    public const string LibrarianRole = "Librarian";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { ReaderRole, LibrarianRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        const string librarianEmail = "librarian@library.local";
        if (await userManager.FindByEmailAsync(librarianEmail) == null)
        {
            var librarian = new ApplicationUser
            {
                UserName = librarianEmail,
                Email = librarianEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(librarian, "Librarian123!");
            if (result.Succeeded)
                await userManager.AddToRolesAsync(librarian, new[] { ReaderRole, LibrarianRole });
        }

        if (!await db.Authors.AnyAsync())
        {
            var tolkien = new Author { FirstName = "J.R.R.", LastName = "Tolkien" };
            var orwell = new Author { FirstName = "George", LastName = "Orwell" };
            var lem = new Author { FirstName = "Stanisław", LastName = "Lem" };

            db.BookCopies.AddRange(
                new BookCopy { Title = "The Hobbit", PublicationYear = 1937, PageCount = 310, Author = tolkien },
                new BookCopy { Title = "The Fellowship of the Ring", PublicationYear = 1954, PageCount = 423, Author = tolkien },
                new BookCopy { Title = "1984", PublicationYear = 1949, PageCount = 328, Author = orwell },
                new BookCopy { Title = "Animal Farm", PublicationYear = 1945, PageCount = 112, Author = orwell },
                new BookCopy { Title = "Solaris", PublicationYear = 1961, PageCount = 204, Author = lem },
                new BookCopy { Title = "The Cyberiad", PublicationYear = 1965, PageCount = 295, Author = lem });

            await db.SaveChangesAsync();
        }
    }
}
