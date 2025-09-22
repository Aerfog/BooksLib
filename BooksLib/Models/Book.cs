namespace BooksLib.Models;

public class Book
{
    private const string EmptyTitleExceptionMessage = "Title cannot be empty or whitespace.";
    private const string EmptyAuthorExceptionMessage = "Author cannot be empty or whitespace.";
    private const string IncorrectPageCountExceptionMessage = "PageCount cannot be less or equals to 0.";

    private string _title = string.Empty;
    private string _author = string.Empty;
    private int _pageCount;

    public required string Title
    {
        get => _title; 
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(EmptyTitleExceptionMessage);
            }
            _title = value;
        }
    }

    public required string Author 
    {
        get => _author;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(EmptyAuthorExceptionMessage);
            }
            _author = value;
        }
    }

    public required int PageCount 
    {
        get => _pageCount;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException(IncorrectPageCountExceptionMessage);
            }
            _pageCount = value;
        }
    }
}
