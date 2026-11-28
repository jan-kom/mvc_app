namespace MVC_app.Models;

public class Loan
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public int BookCopyId { get; set; }
    public BookCopy? BookCopy { get; set; }

    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    // Derived values: not stored in the database
    public DateTime DueDate => BorrowedAt.AddDays(14);
    public bool IsActive => ReturnedAt == null;
}
