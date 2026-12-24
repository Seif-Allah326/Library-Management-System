namespace BookStore;

class Program
{
    static void Main(string[] args)
    {
        LibrarySystem ls = new();
        int books = 1;
        while (true)
        {
            Console.WriteLine("--Welcome to Library System--");
            Console.WriteLine("1.Add Book");
            Console.WriteLine("2.Add Member");
            Console.WriteLine("3.List all Members");
            Console.WriteLine("4.List all Books");
            Console.WriteLine("5.Make Loan");
            Console.WriteLine("6.Return a Book");
            Console.WriteLine("7.Exit");
            Console.WriteLine("What's in your mind?");
            try
            {
                string? input = Console.ReadLine();
                if (input is null) break;
                input = input.ToLower();
                if (input == "1" || input == "add book")
                {
                    var book = new Book();
                    book.ID = books++;
                    Console.Write("Please, Enter the book Title: ");
                    book.Title = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(book.Title))
                    {
                        Console.WriteLine("Please, enter a valid title!");
                        continue;
                    }
                    Console.Write("Please, Enter the book Author: ");
                    book.Author = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(book.Author))
                    {
                        Console.WriteLine("Please, enter a valid Author name!");
                        continue;
                    }
                    ls.books.Add(book);
                }
                else if (input == "2" || input == "add member")
                {
                    var member = new Member();
                    Console.Write("Please, Enter a member ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int memberID))
                    {
                        Console.WriteLine("Please, enter a valid number!");
                        continue;
                    }
                    member.ID = memberID;
                    if (ls.members.FindIndex(x => x.ID == member.ID) != -1)
                    {
                        Console.WriteLine("This ID is already exists, try again later!");
                        continue;
                    }
                    Console.Write("Please, Enter member's name: ");
                    member.Name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(member.Name))
                    {
                        Console.WriteLine("Please, enter a valid name!");
                        continue;
                    }
                    ls.members.Add(member);
                }
                else if (input == "3" || input == "List all Members".ToLower())
                {
                    Console.WriteLine("================All Members================");
                    foreach (var member in ls.members)
                    {
                        Console.WriteLine("Name: {0}, ID: {1}", member.Name, member.ID);
                    }
                }
                else if (input == "4" || input == "List all Books".ToLower())
                {
                    int cnt = 1;
                    foreach (var book in ls.books)
                    {
                        Console.WriteLine("================Book {0}================", cnt++);
                        book.Info();
                        if (!book.IsAvailable)
                        {
                            var loan = ls.loans.Find(y => y.BookID == book.ID && y.ReturnedOn == null);
                            Console.WriteLine($"This book of ID {book.ID} borrowed by {ls.members.Find(x => x.ID == loan.MemberID).Name} at {loan.BorrowedOn.ToString()} and Due at {loan.DueOn.ToString()}");
                        }
                    }
                }
                else if (input == "5" || input == "Make Loan".ToLower())
                {
                    int bookID, memberID;
                    Console.Write("Please, enter the book ID: ");
                    if (!int.TryParse(Console.ReadLine(), out bookID))
                    {
                        Console.WriteLine("Please, enter a valid number!");
                        continue;
                    }
                    Console.Write("Please, enter the member ID: ");
                    if (!int.TryParse(Console.ReadLine(), out memberID))
                    {
                        Console.WriteLine("Please, enter a valid number!");
                        continue;
                    }
                    LoanService.Borrow(ls, bookID, memberID);
                }
                else if (input == "6" || input == "return a book")
                {
                    Console.Write("Please, enter the book ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int bookID))
                    {
                        Console.WriteLine("Please, enter a valid number!");
                        continue;
                    }
                    LoanService.Return(ls, bookID);
                }
                else if (input == "7" || input == "exit") break;
                else Console.WriteLine("Enter a valid input!");
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.ToString());
            }
        }
    }
}