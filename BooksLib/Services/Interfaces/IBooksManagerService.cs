using BooksLib.Models;

namespace BooksLib.Services.Interfaces;

public interface IBooksManagerService
{
    void LoadBooksFromFile(string filePath);
    void SaveBooksToFile(string filePath);
    void AddBook(Book book);
    IEnumerable<Book> GetBooksSortedAlphabetically();
    IEnumerable<Book> FindBooksByTitle(string title);
}
