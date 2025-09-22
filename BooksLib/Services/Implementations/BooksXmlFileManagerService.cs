using BooksLib.Models;
using BooksLib.Services.Interfaces;
using System.Xml.Serialization;

namespace BooksLib.Services.Implementations;

public class BooksXmlFileManagerService : IBooksFileManagerService
{
    private readonly XmlSerializer _xmlSerializer = new XmlSerializer(typeof(List<Book>));

    public IEnumerable<Book> ReadBooksFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<Book>();

        try
        {
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var books = (List<Book>?)_xmlSerializer.Deserialize(fs);
            return books ?? new List<Book>();
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to read books from file '{filePath}'", ex);
        }
    }

    public void WriteBooksToFile(IEnumerable<Book> books, string filePath)
    {
        ArgumentNullException.ThrowIfNull(books);

        try
        {
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            _xmlSerializer.Serialize(fs, new List<Book>(books));
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to write books to file '{filePath}'", ex);
        }
    }
}
