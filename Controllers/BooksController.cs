using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_app.Data;

namespace MVC_app.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _db;

    public BooksController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _db.BookCopies
            .Include(b => b.Author)
            .Include(b => b.Loans)
            .OrderBy(b => b.Title)
            .ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _db.BookCopies
            .Include(b => b.Author)
            .Include(b => b.Loans)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return NotFound();

        return View(book);
    }
}
