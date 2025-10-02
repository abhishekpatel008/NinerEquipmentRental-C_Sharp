namespace ITCS_3112_Lab_1_Checkout;

public class CheckOutRecord
{
    public string itemId { get; set; }
    public Borrower borrower { get; set; }
    public DateTime borrowDate { get; set; }
    public DateTime dueDate { get; set; }
    public DateTime? returnDate { get; set; }

    public CheckOutRecord(string itemId, Borrower borrower, DateTime borrowDate, DateTime dueDate)
    {
        this.itemId = itemId;
        this.borrower = borrower;
        this.borrowDate = borrowDate;
        this.dueDate = dueDate;
        this.returnDate = null; //Set null for unknown date
    }
} 