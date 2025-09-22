using BooksLib.Models;
using BooksLib.Services.Interfaces;

namespace BooksLib.Services.Implementations;

public class BooksManagerService : IBooksManagerService
{
    private readonly List<Book> _books;
    private readonly IBooksFileManagerService _fileService;

    public BooksManagerService(IBooksFileManagerService fileService)
    {
        _fileService = fileService;
        _books = new List<Book>();
    }

    public void AddBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        _books.Add(book);
    }

    public IEnumerable<Book> FindBooksByTitle(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        return _books.Where(book => book.Title.Contains(title, StringComparison.InvariantCultureIgnoreCase))
                     .ToList();
    }

    public IEnumerable<Book> GetBooksSortedAlphabetically()
    {
        return _books.OrderBy(b => b.Author)
                     .ThenBy(b => b.Title)
                     .ToList();
    }

    public void LoadBooksFromFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        var books = _fileService.ReadBooksFromFile(filePath);
        _books.AddRange(books);
    }

    public void SaveBooksToFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        _fileService.WriteBooksToFile(_books, filePath);
    }
}
