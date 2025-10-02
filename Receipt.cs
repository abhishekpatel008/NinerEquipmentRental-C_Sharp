namespace ITCS_3112_Lab_1_Checkout;

public class Receipt
{
    public string message { get; set; }
    public string itemId { get; set; }
    public DateTime timeStamp { get; set; }

    public Receipt(string message, string itemId, DateTime timeStamp)
    {
        this.message = message;
        this.itemId = itemId;
        this.timeStamp = timeStamp;
    }
    
}