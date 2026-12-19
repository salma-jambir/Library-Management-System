using System.Text.Json;

namespace LibraryManagementSystem;

/// <summary>Business logic for the library. Data is saved to a JSON file.</summary>
public class LibraryService
{
    public const int LoanDays = 14;
    public const decimal FinePerDay = 0.50m;

    private readonly string _path;
    private LibraryData _data = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public LibraryService(string path = "library.json")
    {
        _path = path;
        Load();
    }

    public IReadOnlyList<Book> Books => _data.Books;
    public IReadOnlyList<Member> Members => _data.Members;

    public Book AddBook(string title, string author, string isbn)
    {
        var book = new Book
        {
            Id = _data.Books.Count == 0 ? 1 : _data.Books.Max(b => b.Id) + 1,
            Title = title, Author = author, Isbn = isbn
        };
        _data.Books.Add(book);
        Save();
        return book;
    }

    public bool RemoveBook(int id, out string message)
    {
        var book = _data.Books.FirstOrDefault(b => b.Id == id);
        if (book is null) { message = "Book not found."; return false; }
        if (!book.IsAvailable) { message = "This book is currently borrowed."; return false; }
        _data.Books.Remove(book);
        Save();
        message = "Book removed.";
        return true;
    }

    public IEnumerable<Book> SearchBooks(string term) =>
        _data.Books.Where(b =>
            b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            b.Author.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            b.Isbn.Contains(term, StringComparison.OrdinalIgnoreCase));

    public Member AddMember(string name, string email)
    {
        var member = new Member
        {
            Id = _data.Members.Count == 0 ? 1 : _data.Members.Max(m => m.Id) + 1,
            Name = name, Email = email
        };
        _data.Members.Add(member);
        Save();
        return member;
    }

    public bool Borrow(int bookId, int memberId, out string message)
    {
        var book = _data.Books.FirstOrDefault(b => b.Id == bookId);
        var member = _data.Members.FirstOrDefault(m => m.Id == memberId);
        if (book is null) { message = "Book not found."; return false; }
        if (member is null) { message = "Member not found."; return false; }
        if (!book.IsAvailable) { message = "This book is already borrowed."; return false; }

        book.BorrowedByMemberId = memberId;
        book.DueDate = DateTime.Today.AddDays(LoanDays);
        Save();
        message = $"{member.Name} borrowed \"{book.Title}\". Due {book.DueDate:yyyy-MM-dd}.";
        return true;
    }

    public bool Return(int bookId, out string message)
    {
        var book = _data.Books.FirstOrDefault(b => b.Id == bookId);
        if (book is null) { message = "Book not found."; return false; }
        if (book.IsAvailable) { message = "This book is not borrowed."; return false; }

        decimal fine = CalculateFine(book, DateTime.Today);
        book.BorrowedByMemberId = null;
        book.DueDate = null;
        Save();
        message = fine > 0 ? $"Book returned late. Fine: ${fine:0.00}." : "Book returned. Thank you!";
        return true;
    }

    public static decimal CalculateFine(Book book, DateTime today) =>
        book.IsOverdue(today) ? (today.Date - book.DueDate!.Value.Date).Days * FinePerDay : 0m;

    public IEnumerable<Book> OverdueBooks() => _data.Books.Where(b => b.IsOverdue(DateTime.Today));

    private void Load()
    {
        if (!File.Exists(_path)) return;
        try
        {
            _data = JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(_path)) ?? new LibraryData();
        }
        catch (JsonException)
        {
            Console.WriteLine("Warning: the data file is damaged. Starting with an empty library.");
            _data = new LibraryData();
        }
    }

    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_data, JsonOptions));

    public class LibraryData
    {
        public List<Book> Books { get; set; } = new();
        public List<Member> Members { get; set; } = new();
    }
}
