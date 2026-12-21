using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Library.Infrastructure.Data;

public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
{
    public LibraryContext CreateDbContext(string[] args)
    {
        var dbPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "library.db"));
        if (!Directory.Exists(Path.GetDirectoryName(dbPath)))
        {
            dbPath = Path.GetFullPath("library.db");
        }

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        return new LibraryContext(options);
    }
}
