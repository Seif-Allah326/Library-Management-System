namespace BookStore;

static class LoanService
{
    public static bool Borrow(LibrarySystem ls, int bookID, int memberID)
    {
        int index = ls.books.FindIndex(x => x.ID == bookID);
        if (index == -1)
        {
            Console.WriteLine("Book's not found!");
            return false;
        }
        Book book = ls.books[index];
        List<Loan> loans = ls.loans;
        var member = ls.members.Find(x=> x.ID == memberID);
        if (member is null)
        {
            Console.WriteLine("Sorry, you're not member here!");
            return false;
        }
        var loan = new Loan
        {
            BookID = bookID,
            MemberID = memberID,
        };
        if (book.IsAvailable)
        {
            book.IsAvailable = false;
            loan.BorrowedOn = DateTime.Now;
            loan.DueOn = loan.BorrowedOn.AddDays(14);
            ls.loans.Add(loan);
            Console.WriteLine("Book's has been borrowed successfully!");
            Console.WriteLine($"Borrowed at {loan.BorrowedOn}");
            Console.WriteLine($"Duo at {loan.DueOn}");
            return true;
        }
        var loan2 = ls.loans.Find(x => x.BookID == bookID && x.ReturnedOn == null);
        Console.WriteLine($"Sorry, This book with ID {book.ID} borrowed by {ls.members.Find(y => y.ID == loan2.MemberID).Name} at {loan2.BorrowedOn.ToString()} and finishes at {loan2.DueOn.ToString()}"); // enough for now.
        return false;
    }
    public static bool Return(LibrarySystem ls, int bookID)
    {
        int index = ls.books.FindIndex(x => x.ID == bookID);
        if (index == -1)
        {
            Console.WriteLine("This book is out of our library system!");
            return false;
        }
        Book book = ls.books[index];
        if(book.IsAvailable)
        {
            Console.WriteLine("The book is already exists!");
            return false;
        }
        book.IsAvailable = true;
        Loan loan = ls.loans.Find(x => x.BookID == book.ID && x.ReturnedOn == null);
        loan.ReturnedOn = DateTime.Now;
        Console.WriteLine("Book has been returned Successfully!");
        return true;
    }
}