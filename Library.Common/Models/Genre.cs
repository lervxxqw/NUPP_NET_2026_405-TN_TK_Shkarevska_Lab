namespace Library.Common.Models;

public class Genre : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public Genre()
    {
        Id = Guid.NewGuid();
    }

    public Genre(string name)
        : this()
    {
        Name = name;
    }
}
