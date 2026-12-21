namespace Library.Common.Models;

public abstract class Person : IEntity
{
    // статичне поле
    public static int CreatedPersonsCount;

    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    // статичний конструктор
    static Person()
    {
        CreatedPersonsCount = 0;
    }

    // конструктор
    public Person()
    {
        Id = Guid.NewGuid();
        CreatedPersonsCount++;
    }

    // конструктор
    public Person(string firstName, string lastName, DateTime birthDate)
        : this()
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
    }

    // метод
    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }

    // метод
    public int GetAge()
    {
        var today = DateTime.Today;
        var age = today.Year - BirthDate.Year;
        if (BirthDate.Date > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    // статичний метод
    public static int GetCreatedPersonsCount()
    {
        return CreatedPersonsCount;
    }
}
