namespace ITCS_3112_Lab_1_Checkout;

public interface INotifier
{
    void DueSoon(Borrower borrower, CheckOutRecord checkOutRecord);
    void OverDue(Borrower borrower, CheckOutRecord checkOutRecord);
}