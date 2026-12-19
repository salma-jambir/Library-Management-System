using LibraryManagementSystem;

var library = new LibraryService();

if (library.Books.Count == 0)
{
    // Sample data so the menu is not empty on the first run
    library.AddBook("Clean Code", "Robert C. Martin", "9780132350884");
    library.AddBook("The Pragmatic Programmer", "Andrew Hunt", "9780135957059");
    library.AddBook("Introduction to Algorithms", "Thomas H. Cormen", "9780262046305");
    library.AddMember("Amina Ali", "amina@example.com");
}

while (true)
{
    Console.WriteLine("""

    ===== Library Management System =====
    1. List books            6. Add member
    2. Search books          7. List members
    3. Add book              8. Borrow a book
    4. Remove book           9. Return a book
    5. Overdue books         0. Exit
    """);
    Console.Write("Choose an option: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Print(library.Books); break;
        case "2": Print(library.SearchBooks(ReadText("Search (title, author or ISBN)")).ToList()); break;
        case "3":
            var book = library.AddBook(ReadText("Title"), ReadText("Author"), ReadText("ISBN"));
            Console.WriteLine($"Added: {book}");
            break;
        case "4":
            library.RemoveBook(ReadInt("Book id"), out var removeMessage);
            Console.WriteLine(removeMessage);
            break;
        case "5":
            var overdue = library.OverdueBooks().ToList();
            Console.WriteLine(overdue.Count == 0 ? "No overdue books." : "Overdue books:");
            Print(overdue);
            break;
        case "6":
            var member = library.AddMember(ReadText("Name"), ReadText("Email"));
            Console.WriteLine($"Added: {member}");
            break;
        case "7": Print(library.Members); break;
        case "8":
            library.Borrow(ReadInt("Book id"), ReadInt("Member id"), out var borrowMessage);
            Console.WriteLine(borrowMessage);
            break;
        case "9":
            library.Return(ReadInt("Book id"), out var returnMessage);
            Console.WriteLine(returnMessage);
            break;
        case "0": Console.WriteLine("Goodbye!"); return;
        default: Console.WriteLine("Invalid option. Please choose a number from the menu."); break;
    }
}

static void Print<T>(IReadOnlyList<T> items)
{
    if (items.Count == 0) { Console.WriteLine("Nothing to show."); return; }
    foreach (var item in items) Console.WriteLine(item);
}

static string ReadText(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var text = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(text)) return text;
        Console.WriteLine("This field cannot be empty.");
    }
}

static int ReadInt(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        if (int.TryParse(Console.ReadLine(), out var value)) return value;
        Console.WriteLine("Please enter a number.");
    }
}
