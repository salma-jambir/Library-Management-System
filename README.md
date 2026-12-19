# Library Management System

A console application built with **C# and .NET 8** for managing a small library: books, members, borrowing, returns and overdue fines. Data is saved automatically to a JSON file.

## Features
- Add, remove, list and search books (by title, author or ISBN)
- Register and list members
- Borrow and return books with a 14-day loan period
- Overdue list and automatic late fine ($0.50 per day)
- Prevents borrowing a book that is already out, and removing a borrowed book
- Data saved in `library.json`, with a safe fallback if the file is damaged
- Input validation for every menu option

## Concepts used
Object-oriented design (separate `Book`, `Member` and `LibraryService` classes), LINQ, `System.Text.Json` serialization, nullable reference types, and separation of business logic from the user interface.

## Project structure
```
library-management-system/
├── Program.cs                      Menu and user input
├── LibraryService.cs               Library logic and JSON storage
├── Book.cs
├── Member.cs
├── LibraryManagementSystem.csproj
└── README.md
```

## Getting started
Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/salma-jambir/library-management-system.git
cd library-management-system
dotnet run
```

On the first run the app adds three sample books and one member so you can try the menu right away.

## Menu
```
1. List books            6. Add member
2. Search books          7. List members
3. Add book              8. Borrow a book
4. Remove book           9. Return a book
5. Overdue books         0. Exit
```

## Ideas for the future
- Unit tests for `LibraryService` (xUnit)
- Replace JSON with SQLite or SQL Server
- Windows Forms or web interface

## Author
Salma Mohamoud, [GitHub](https://github.com/salma-jambir)
