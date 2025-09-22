using BooksLib.Models;

namespace BooksLib.Services.Interfaces;

public interface IBooksFileManagerService
{
    public IEnumerable<Book> ReadBooksFromFile(string filePath);
    public void WriteBooksToFile(IEnumerable<Book> books, string filePath);
}
