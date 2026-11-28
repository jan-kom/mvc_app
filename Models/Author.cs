using System.ComponentModel.DataAnnotations;

namespace MVC_app.Models;

public class Author
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(100)]
    public string LastName { get; set; } = "";

    public List<BookCopy> BookCopies { get; set; } = new();

    public string FullName => $"{FirstName} {LastName}";
}
