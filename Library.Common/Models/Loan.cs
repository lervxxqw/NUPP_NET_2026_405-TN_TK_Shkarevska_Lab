namespace Library.Common.Models;

public class Loan : IEntity
{
    public Guid Id { get; set; }
    public Guid ReaderId { get; set; }
    public Guid BookId { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public Loan()
    {
        Id = Guid.NewGuid();
        BorrowedAt = DateTime.UtcNow;
    }
}
