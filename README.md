# Library Management System

A C# console application for running a small library: books, members, and loans. Built as a first working version from a written client brief, with no database yet: all data lives in memory.

## Features

- Add books with a title and author. Each book ID represents one physical copy.
- Register members with a unique ID and a name.
- List all books with their availability, and for a borrowed book the current borrower and due date.
- Lend a book to a member, with a 14-day loan period calculated from the borrow date.
- Return a book so it becomes available again.
- Reject invalid input with a clear message instead of crashing: unknown book or member IDs, duplicate member IDs, empty titles or names, and non-numeric input.

## How to run

Requirements: .NET SDK 8.0 or later.

```
dotnet run
```

Then pick an option from the menu by typing its number.

## How it works

The app is split so that the rules live away from the console:

- `Program.cs`: the menu loop. It reads input, calls the right method, and prints the result. It never touches the loan logic.
- `LoanService.cs`: the borrowing rules. Who may borrow, when a book is unavailable, what a return does, and the 14-day due date.
- `LibrarySystem.cs`: the in-memory store, three lists for books, members and loans.
- `Book.cs`, `Member.cs`, `Loan.cs`: plain data classes.

A `Loan` keeps the book ID, the member ID, the borrow date, the due date, and a nullable return date. A loan with no return date is the active loan for that book. That is how the app tells a current loan from a finished one.

## Rules

- One book ID is one copy. Two copies of the same title are two separate books.
- The loan period is 14 days, calculated in one place so it is easy to change.
- A borrowed book cannot be lent again until it is returned.
- Nothing is deleted. Every loan stays in the history.
- Data is in memory only, so it resets when the app closes.

## Project structure

```
BookStore/
├── Program.cs
├── LibrarySystem.cs
├── LoanService.cs
├── Book.cs
├── Member.cs
└── Loan.cs
```

## What's next

- Replace the in-memory lists with EF Core and SQL Server, so the data survives a restart.
- Extract repository interfaces (`IBookRepository`, `ILoanRepository`) and pass them to `LoanService` through its constructor, so the storage can be swapped without touching the rules.
- Move printing out of the service and return results instead, so the console becomes one of several possible front ends.
- Turn the same domain into an ASP.NET Core Web API.

## Author

Seif Allah, [github.com/Seif-Allah326](https://github.com/Seif-Allah326)