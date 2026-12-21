namespace Library.Infrastructure.Models;

public class ReaderProfileModel
{
    public Guid Id { get; set; }
    public Guid ReaderId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
    public ReaderModel? Reader { get; set; }
}
