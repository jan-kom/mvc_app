using System.ComponentModel.DataAnnotations;

namespace MVC_app.Models;

public class BookCopy
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    [Range(1, 2100, ErrorMessage = "Enter a valid publication year.")]
    public int PublicationYear { get; set; }

    [Range(1, 100000, ErrorMessage = "Enter a valid page count.")]
    public int PageCount { get; set; }

    [Required(ErrorMessage = "Select an author.")]
    public int? AuthorId { get; set; }
    public Author? Author { get; set; }

    public List<Loan> Loans { get; set; } = new();

    // Derived, not stored. Requires Loans to be loaded.
    public bool IsAvailable => !Loans.Any(l => l.ReturnedAt == null);
}
