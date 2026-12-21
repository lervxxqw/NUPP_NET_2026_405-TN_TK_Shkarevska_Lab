namespace Library.Infrastructure.Models;

public class ReaderModel : PersonModel
{
    public string LibraryCardNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int BorrowedBooksCount { get; set; }
    public ReaderProfileModel? Profile { get; set; }
    public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();
}
