namespace Library.Common.Models;

public class ReaderProfile : IEntity
{
    public Guid Id { get; set; }
    public Guid ReaderId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public ReaderProfile()
    {
        Id = Guid.NewGuid();
        RegisteredAt = DateTime.UtcNow;
    }
}
