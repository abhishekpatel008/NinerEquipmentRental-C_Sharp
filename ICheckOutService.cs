namespace ITCS_3112_Lab_1_Checkout;

public interface ICheckOutService
{
    ICatalog GetCatalog();
    Receipt BorrowItem(string itemId, Borrower borrower, DateTime borrowDate, DateTime dueDate);
    Receipt ReturnItem(string itemId);
    List<CheckOutRecord> ListActiveLoans();
    List<CheckOutRecord> FindDueSoon(TimeSpan window);
    List<CheckOutRecord> FindOverdue();
    void MarkLost(string itemId);
}