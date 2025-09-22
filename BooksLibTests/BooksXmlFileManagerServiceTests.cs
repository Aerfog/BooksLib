using BooksLib.Models;
using BooksLib.Services.Implementations;

namespace BooksLibTests;

[TestFixture]
public class BooksXmlFileManagerServiceTests
{
    private const int TestPageCount = 100;
    private BooksXmlFileManagerService _fileService;
    private List<Book> _booksList;
    private string _tempFilePath;
    private string InvalidFilePath = "C:\\broken\\path\\books.xml";

    [SetUp]
    public void Setup()
    {
        _fileService = new BooksXmlFileManagerService();
        SetUpBooksList();
        _tempFilePath = Path.GetTempFileName();
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_tempFilePath))
            File.Delete(_tempFilePath);
    }

    [Test]
    public void WriteBooksToFile_ThenReadBooksFromFile_ShouldReturnSameBooks()
    {
        _fileService.WriteBooksToFile(_booksList, _tempFilePath);
        var readBooks = _fileService.ReadBooksFromFile(_tempFilePath).ToList();

        Assert.That(readBooks.Count, Is.EqualTo(_booksList.Count));
        Assert.That(readBooks.Select(b => b.Title), Is.EquivalentTo(_booksList.Select(b => b.Title)));
        Assert.That(readBooks.Select(b => b.Author), Is.EquivalentTo(_booksList.Select(b => b.Author)));
        Assert.That(readBooks.Select(b => b.PageCount), Is.EquivalentTo(_booksList.Select(b => b.PageCount)));
    }

    [Test]
    public void ReadBooksFromFile_WhenFileDoesNotExist_ShouldReturnEmptyList()
    {
        var books = _fileService.ReadBooksFromFile(InvalidFilePath);
        Assert.That(books, Is.Empty);
    }

    [Test]
    public void WriteBooksToFile_WhenBooksIsNull_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _fileService.WriteBooksToFile(null!, _tempFilePath));
    }

    [Test]
    public void ReadBooksFromFile_WhenFileIsInvalid_ShouldThrowIOException()
    {
        File.WriteAllText(_tempFilePath, "Invalid XML content");
        Assert.Throws<IOException>(() => _fileService.ReadBooksFromFile(_tempFilePath));
    }

    [Test]
    public void WriteBooksToFile_WhenPathIsInvalid_ShouldThrowIOException()
    {
        Assert.Throws<IOException>(() => _fileService.WriteBooksToFile(_booksList, InvalidFilePath));
    }

    private void SetUpBooksList()
    {
        _booksList = new List<Book>()
        {
            new Book { Title = "The Little Mermaid", Author = "Andersen", PageCount = TestPageCount },
            new Book { Title = "The Ugly Duckling", Author = "Andersen", PageCount = TestPageCount },
            new Book { Title = "The Emperor's New Clothes", Author = "Andersen", PageCount = TestPageCount },
            new Book { Title = "The Shining", Author = "King", PageCount = TestPageCount },
            new Book { Title = "It", Author = "King", PageCount = TestPageCount },
            new Book { Title = "Misery", Author = "King", PageCount = TestPageCount },
            new Book { Title = "A Brief History of Time", Author = "Hawking", PageCount = TestPageCount },
            new Book { Title = "The Universe in a Nutshell", Author = "Hawking", PageCount = TestPageCount },
            new Book { Title = "Black Holes and Baby Universes", Author = "Hawking", PageCount = TestPageCount },
        };
    }
}
