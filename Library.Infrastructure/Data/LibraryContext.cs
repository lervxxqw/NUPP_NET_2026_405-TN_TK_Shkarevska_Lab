using Library.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public class LibraryContext : IdentityDbContext<ApplicationUser>
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<PersonModel> Persons => Set<PersonModel>();
    public DbSet<ReaderModel> Readers => Set<ReaderModel>();
    public DbSet<LibrarianModel> Librarians => Set<LibrarianModel>();
    public DbSet<ReaderProfileModel> ReaderProfiles => Set<ReaderProfileModel>();
    public DbSet<AuthorModel> Authors => Set<AuthorModel>();
    public DbSet<BookModel> Books => Set<BookModel>();
    public DbSet<LoanModel> Loans => Set<LoanModel>();
    public DbSet<GenreModel> Genres => Set<GenreModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PersonModel>(entity =>
        {
            entity.ToTable("Persons");
            entity.HasKey(person => person.Id);
            entity.Property(person => person.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(person => person.LastName).HasMaxLength(100).IsRequired();
            entity.UseTptMappingStrategy();
        });

        modelBuilder.Entity<ReaderModel>(entity =>
        {
            entity.ToTable("Readers");
            entity.Property(reader => reader.LibraryCardNumber).HasMaxLength(50).IsRequired();
            entity.Property(reader => reader.Email).HasMaxLength(150).IsRequired();
            entity.HasIndex(reader => reader.LibraryCardNumber).IsUnique();
            entity.HasOne(reader => reader.Profile)
                .WithOne(profile => profile.Reader)
                .HasForeignKey<ReaderProfileModel>(profile => profile.ReaderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(reader => reader.Loans)
                .WithOne(loan => loan.Reader)
                .HasForeignKey(loan => loan.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LibrarianModel>(entity =>
        {
            entity.ToTable("Librarians");
            entity.Property(librarian => librarian.EmployeeCode).HasMaxLength(50).IsRequired();
            entity.Property(librarian => librarian.Department).HasMaxLength(100).IsRequired();
            entity.Property(librarian => librarian.Salary).HasPrecision(10, 2);
        });

        modelBuilder.Entity<ReaderProfileModel>(entity =>
        {
            entity.ToTable("ReaderProfiles");
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.Address).HasMaxLength(250).IsRequired();
            entity.Property(profile => profile.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.HasIndex(profile => profile.ReaderId).IsUnique();
        });

        modelBuilder.Entity<AuthorModel>(entity =>
        {
            entity.ToTable("Authors");
            entity.HasKey(author => author.Id);
            entity.Property(author => author.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(author => author.LastName).HasMaxLength(100).IsRequired();
            entity.Property(author => author.Country).HasMaxLength(100).IsRequired();
            entity.HasMany(author => author.Books)
                .WithOne(book => book.Author)
                .HasForeignKey(book => book.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookModel>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(200).IsRequired();
            entity.Property(book => book.Isbn).HasMaxLength(30).IsRequired();
            entity.Property(book => book.Price).HasPrecision(10, 2);
            entity.HasIndex(book => book.Isbn).IsUnique();
            entity.HasMany(book => book.Loans)
                .WithOne(loan => loan.Book)
                .HasForeignKey(loan => loan.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(book => book.Genres)
                .WithMany(genre => genre.Books)
                .UsingEntity(join => join.ToTable("BookGenres"));
        });

        modelBuilder.Entity<LoanModel>(entity =>
        {
            entity.ToTable("Loans");
            entity.HasKey(loan => loan.Id);
        });

        modelBuilder.Entity<GenreModel>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(genre => genre.Id);
            entity.Property(genre => genre.Name).HasMaxLength(80).IsRequired();
            entity.HasIndex(genre => genre.Name).IsUnique();
        });
    }
}
