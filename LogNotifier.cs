namespace ITCS_3112_Lab_1_Checkout;

public class LogNotifier : INotifier
{
    public void DueSoon(Borrower borrower, CheckOutRecord checkOutRecord)
    {
        Console.WriteLine($"REMINDER: Item {checkOutRecord.itemId} is due soon for {borrower.Name} {borrower.Email}");
    }

    public void OverDue(Borrower borrower, CheckOutRecord checkOutRecord)
    {
        Console.WriteLine($"OVERDUE REMINDER: Item {checkOutRecord.itemId} is overdue for {borrower.Name} {borrower.Email}");
    }
}