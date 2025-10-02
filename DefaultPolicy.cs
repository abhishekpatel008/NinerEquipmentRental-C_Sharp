namespace ITCS_3112_Lab_1_Checkout;

public class DefaultPolicy : IPolicy
{
    public bool CanCheckout(Item item)
    {
        return item != null && item.Status == ItemStatus.AVAILABLE;
    }

    public DateTime NormalizeDueDate(DateTime proposedDate)
    {
        var maxDueDate = DateTime.Now.AddDays(15);
        return proposedDate > maxDueDate ? maxDueDate : proposedDate;
    }
}