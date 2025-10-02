namespace ITCS_3112_Lab_1_Checkout;

public class InMemoryRepository : IRepository
{
    private readonly Dictionary<string, Item> _items = new Dictionary<string, Item>();
    private readonly List<CheckOutRecord> _checkOutRecords = new List<CheckOutRecord>();

    public void SaveItem(Item item)
    {
        _items[item.ItemId] = item;
    }

    public Item GetItem(string itemId)
    {
        if (_items.TryGetValue(itemId, out Item item))
        {
            return item;
        }
        return null;
    }

    public List<Item> AllItems()
    {
        return _items.Values.ToList();
    }

    public void SaveRecord(CheckOutRecord checkOutRecord)
    {
        _checkOutRecords.Add(checkOutRecord);
    }

    public CheckOutRecord GetActiveRecordFor(string itemId)
    {
        return _checkOutRecords.FirstOrDefault(x => x.itemId == itemId);
    }

    public List<CheckOutRecord> AllRecords()
    {
        return _checkOutRecords;
    }
}