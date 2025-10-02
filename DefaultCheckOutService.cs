namespace ITCS_3112_Lab_1_Checkout;

public class DefaultCheckOutService : ICheckOutService
{
    private readonly IRepository _repository;
    private readonly IPolicy _policy;
    private readonly INotifier _notifier;
    private readonly IClock _clock;
    private readonly ICatalog _catalog;

    public DefaultCheckOutService(IRepository repository, IPolicy policy, INotifier notifier, IClock clock)
    {
        _repository = repository;
        _policy = policy;
        _notifier = notifier;
        _clock = clock;
        _catalog = new EquipmentCatalog(repository);
    }

    public ICatalog GetCatalog()
    {
        return _catalog;
    }

    public Receipt BorrowItem(string itemId, Borrower borrower, DateTime borrowDate, DateTime dueDate)
    {
        var item = _repository.GetItem(itemId);

        if (!_policy.CanCheckout(item))
        {
            return new Receipt($"Can not check out Item #{itemId}. " +
                               $"Item not available as of {_clock.DateToday()}.", itemId, _clock.DateToday());
        }
        
        var normalizeDueDate = _policy.NormalizeDueDate(dueDate);
        var record = new CheckOutRecord(itemId, borrower, borrowDate, normalizeDueDate);

        item.Status = ItemStatus.CHECKED_OUT;
        _repository.SaveItem(item);
        _repository.SaveRecord(record);
        
        return new Receipt($"\nItem #{itemId} checked out successfully. " +
                           $"Due: {normalizeDueDate}.", itemId, normalizeDueDate);
    }
    
    public Receipt ReturnItem(string itemId)
    {
        var item = _repository.GetItem(itemId);
        var activeRecord = _repository.GetActiveRecordFor(itemId); 
        
        if (item == null)
        {
            return new Receipt($"Item {itemId} not found.", itemId, _clock.DateToday());
        }

        if (activeRecord == null)
        {
            return new Receipt($"Item {itemId} not found.", itemId, _clock.DateToday());
        }

        activeRecord.returnDate = _clock.DateToday();
        item.Status = ItemStatus.AVAILABLE;
        _repository.SaveItem(item);
        
        return new Receipt($"Item #{itemId} returned successfully.", itemId, _clock.DateToday());

    }

    public void MarkLost(string itemId)
    {
        var item = _repository.GetItem(itemId);
        if (item != null)
        {
            item.Status = ItemStatus.LOST;
            _repository.SaveItem(item);
        }
    }

    public List<CheckOutRecord> ListActiveLoans()
    {
        return _repository.AllRecords().Where(r=>r.returnDate == null).ToList();
    }

    public List<CheckOutRecord> FindDueSoon(TimeSpan window)
    {
        var now = _clock.DateToday();
        return _repository.AllRecords().Where(r => r.returnDate == null && r.dueDate > now
        && r.dueDate <= now.Add(window)).ToList();
    }

    public List<CheckOutRecord> FindOverdue()
    {
        var now = _clock.DateToday();
        return _repository.AllRecords().Where
            (r => r.returnDate == null && r.dueDate < now).ToList();
    }
} //End class