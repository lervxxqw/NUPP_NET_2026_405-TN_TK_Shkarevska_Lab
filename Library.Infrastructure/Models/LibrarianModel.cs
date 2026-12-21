namespace Library.Infrastructure.Models;

public class LibrarianModel : PersonModel
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }
}
