namespace ITCS_3112_Lab_1_Checkout;

public class EquipmentCatalog : ICatalog
{
    private readonly IRepository _repository;

    public EquipmentCatalog(IRepository repository)
    {
        _repository = repository;
    }

    public List<Item> ListAvailable()
    {   
        return (List<Item>)_repository.AllItems().Where(item => item.Status == ItemStatus.AVAILABLE).ToList();
    }

    public List<Item> ListUnavailable()
    {
        return _repository.AllItems().Where (item => item.Status != ItemStatus.AVAILABLE).ToList();
    }

    public Item FindByItemId(string itemId)
    {
        return _repository.GetItem(itemId);
    }
}