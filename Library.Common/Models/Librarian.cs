namespace Library.Common.Models;

public class Librarian : Person
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    // конструктор
    public Librarian()
    {
    }

    // конструктор
    public Librarian(string firstName, string lastName, DateTime birthDate, string employeeCode, string department, decimal salary)
        : base(firstName, lastName, birthDate)
    {
        EmployeeCode = employeeCode;
        Department = department;
        Salary = salary;
    }

    // метод
    public void RegisterReader(Reader reader)
    {
        if (string.IsNullOrWhiteSpace(reader.LibraryCardNumber))
        {
            reader.LibraryCardNumber = $"LIB-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        }
    }

    // статичний метод
    public static Librarian CreateHeadLibrarian(string firstName, string lastName)
    {
        return new Librarian(firstName, lastName, new DateTime(1985, 1, 1), "EMP-HEAD", "Administration", 25000m);
    }
}
