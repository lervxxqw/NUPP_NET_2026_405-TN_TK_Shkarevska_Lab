using Library.Common.Models;

namespace Library.Common.Extensions;

public static class BookExtensions
{
    // метод розширення
    public static bool IsClassic(this Book book)
    {
        return book.PublicationYear > 0 && book.PublicationYear < 1970;
    }

    // метод розширення
    public static string FormatCatalogLine(this Book book)
    {
        var classicMark = book.IsClassic() ? " [класика]" : string.Empty;
        return $"{book.Title} | ISBN {book.Isbn} | доступно: {book.AvailableCopies}{classicMark}";
    }
}
