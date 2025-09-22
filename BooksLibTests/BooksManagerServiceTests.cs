using BooksLib.Models;
using BooksLib.Services.Implementations;
using BooksLib.Services.Interfaces;
using Moq;

namespace BooksLibTests;

[TestFixture]
public class BooksManagerServiceTests
{
    private const int TestPageCount = 100;
    private const string FilePath = "path";

    private Mock<IBooksFileManagerService> _mockFileService;

    private BooksManagerService _booksService;
    private List<Book> _booksList;

    [SetUp]
    public void Setup()
    {
        _mockFileService = new Mock<IBooksFileManagerService>();
        _booksService = new BooksManagerService(_mockFileService.Object);
        SetUpBooksList();
    }

    [Test]
    public void AddBook_ShouldAddBookToList()
    {
        var book = _booksList.First();

        _booksService.AddBook(book);

        var books = _booksService.FindBooksByTitle(book.Title);
        Assert.That(books, Is.Not.Null);
        Assert.That(books.Count(), Is.EqualTo(1));
        Assert.That(books, Contains.Item(book));
    }

    [Test]
    public void AddBook_IfBookIsNull_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _booksService.AddBook(null!));
    }

    [Test]
    public void FindBooksByTitle_WhenTitleIsEmpty_ShouldReturnAllBooks()
    {
        ArrangeTestData();

        var result = _booksService.FindBooksByTitle(string.Empty);

        Assert.That(result.Count(), Is.EqualTo(_booksList.Count));
    }

    [Test]
    public void FindBooksByTitle_WhenTitleIsNull_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _booksService.FindBooksByTitle(null!));
    }

    [Test]
    public void FindBooksByTitle_ShouldReturnMatchingBooks()
    {
        ArrangeTestData();
        var titlePart = "The";
        var expectedBooks = _booksList.Where(book => book.Title.Contains(titlePart, StringComparison.InvariantCultureIgnoreCase))
                                      .ToList();

        var result = _booksService.FindBooksByTitle(titlePart);

        Assert.That(result.Count(), Is.EqualTo(5));
        Assert.That(result, Is.EquivalentTo(expectedBooks));
    }

    [Test]
    public void GetBooksSortedAlphabetically_ShouldReturnBooksSortedByAuthorThenTitle()
    {
        ArrangeTestData();
        var expectedOrder = _booksList
           .OrderBy(book => book.Author)
           .ThenBy(book => book.Title)
           .ToList();

        var sortedBooks = _booksService.GetBooksSortedAlphabetically().ToList();

        Assert.That(sortedBooks, Is.EqualTo(expectedOrder));
    }

    [Test]
    public void GetBooksSortedAlphabetically_WhenBooksListIsEmpty_ShouldReturnsEmptyList()
    {
        var sortedBooks = _booksService.GetBooksSortedAlphabetically().ToList();

        Assert.That(sortedBooks, Is.EqualTo(new List<Book>()));
    }

    [Test]
    public void LoadBooksFromFile_ShouldCallFileServiceAndAddBooks()
    {
        _mockFileService.Setup(service => service.ReadBooksFromFile(It.IsAny<string>()))
                        .Returns(_booksList);

        _booksService.LoadBooksFromFile(FilePath);
        var allBooks = _booksService.GetBooksSortedAlphabetically();

        Assert.That(allBooks.Count(), Is.EqualTo(_booksList.Count));
        Assert.That(allBooks, Is.EquivalentTo(_booksList));
        _mockFileService.Verify(service => service.ReadBooksFromFile(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void SaveBooksToFile_ShouldCallFileServiceWithCurrentBooks()
    {
        ArrangeTestData();

        _booksService.SaveBooksToFile(FilePath);

        _mockFileService.Verify(service =>
            service.WriteBooksToFile(
                It.Is<IEnumerable<Book>>(books => books.SequenceEqual(_booksList)),
                It.IsAny<string>()),
            Times.Once);
    }

    [Test]
    public void LoadBooksFromFile_WhenPathIsEmpty_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _booksService.LoadBooksFromFile(string.Empty));
    }

    [Test]
    public void SaveBooksToFile_WhenPathIsEmpty_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _booksService.SaveBooksToFile(string.Empty));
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

    private void ArrangeTestData()
    {
        foreach (var book in _booksList)
        {
            _booksService.AddBook(book);
        }
    }
}
