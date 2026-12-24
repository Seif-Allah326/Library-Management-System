namespace BookStore;

class Loan
{
    public int MemberID {set; get;}
    public int BookID {set; get;} 
    public DateTime BorrowedOn {set; get;}
    public DateTime DueOn {set; get;}
    public DateTime? ReturnedOn {set; get;}
}