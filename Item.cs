namespace ITCS_3112_Lab_1_Checkout;

public class Item
{
    public string ItemId { get; private set; }
    public string Name { get; set; }
    public Category Category { get; set; }
    public Condition Condition { get; set; }
    public ItemStatus Status { get; set; }

    public Item(string itemId, string itemName, Category category, Condition condition, ItemStatus status)
    {
        this.ItemId = itemId;
        this.Name = itemName;
        this.Category = category;
        this.Condition = condition;
        this.Status = status;
    }
}