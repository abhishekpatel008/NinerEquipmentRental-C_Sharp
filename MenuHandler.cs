namespace ITCS_3112_Lab_1_Checkout;

public class MenuHandler
{
    private readonly ICatalog _catalog;
    private readonly ICheckOutService _checkoutService;
    private readonly IRepository _repository;

    public MenuHandler(ICatalog catalog, ICheckOutService checkoutService, IRepository repository)
    {
        _catalog = catalog;
        _checkoutService = checkoutService;
        _repository = repository;
    }

    public void AddItemToInventory()
    {
        Console.WriteLine("=== Add New Item To Inventory ===");
        
        Console.WriteLine("Enter ItemID: ");
        var itemId = Console.ReadLine();

        if (_catalog.FindByItemId(itemId) != null)
        {
            Console.WriteLine("Item already exists");
            return;
        }
        
        Console.WriteLine("Enter Item Name: ");
        var itemName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(itemName))
        {
            Console.WriteLine("Enter Item Name: ");
        }
        
        Console.WriteLine("Available categories:");
        var categories = Enum.GetValues(typeof(Category));
        
        for (int i = 0; i < categories.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {categories.GetValue(i)}");
        }
        Console.Write("Select category (1-{0}): ", categories.Length);
        var categoryInput = Console.ReadLine();
            
        Console.WriteLine("Available conditions:");
        var conditions = Enum.GetValues(typeof(Condition));
        for (int i = 0; i < conditions.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {conditions.GetValue(i)}");
        }
        Console.Write("Select condition (1-{0}): ", conditions.Length);
        var conditionInput = Console.ReadLine();

        if (int.TryParse(categoryInput, out int categoryIndex) && 
            int.TryParse(conditionInput, out int conditionIndex) &&
            categoryIndex >= 1 && categoryIndex <= categories.Length &&
            conditionIndex >= 1 && conditionIndex <= conditions.Length)
        {
            var category = (Category)categories.GetValue(categoryIndex - 1);
            var condition = (Condition)conditions.GetValue(conditionIndex - 1);
                
            var item = new Item(itemId, itemName, category, condition, ItemStatus.AVAILABLE);
            _repository.SaveItem(item);
                
            Console.WriteLine($"Item {itemId} added successfully!");
        }
        else
        {
            Console.WriteLine("Invalid category or condition selection.");
        }
    }

    public void ListAvailableItems()
    {
        Console.WriteLine("=== List Available Items === \n");
        var availableItems = _catalog.ListAvailable();
        
        if (!availableItems.Any())
        {
            Console.WriteLine("No available items.");
            return;
        }
        
        Console.WriteLine(" ID       | Name            | Category     | Status       | Condition   |");
        Console.WriteLine("----------|-----------------|--------------|--------------|-------------|");
        foreach (var item in availableItems)
        {
            Console.WriteLine($" {item.ItemId,-8} | {item.Name,-15} | {item.Category,-12} | {item.Status,-12} " +
                              $"| {item.Condition,-12}|");
        }
    }
    
    public void ListUnavailableItems()
    {
        Console.WriteLine("=== List Unavailable Items ===");
        var unavailableItems = _catalog.ListUnavailable();
        
        if (!unavailableItems.Any())
        { 
            Console.WriteLine("No unavailable items.");
            return; 
        }
        
        Console.WriteLine(" ID       | Name            | Category     | Status       | Condition   |");
        Console.WriteLine("----------|-----------------|--------------|--------------|-------------|");
        foreach (var item in unavailableItems)
        {
            Console.WriteLine($" {item.ItemId,-8} | {item.Name,-15} | {item.Category,-12} | {item.Status,-12} " +
                              $"| {item.Condition,-12}|");
        }
    }
    
    public void CheckoutItem()
    {
        Console.WriteLine("=== Check Out Item ===");
            
        Console.Write("Enter item ID: ");
        string itemId = Console.ReadLine();
            
        Console.Write("Enter borrower name: ");
        string borrowerName = Console.ReadLine();
            
        Console.Write("Enter borrower email: ");
        string borrowerEmail = Console.ReadLine();
            
        Console.Write("Enter due date (YYYY-MM-DD): ");
        var dueDateInput = Console.ReadLine();

        if (DateTime.TryParse(dueDateInput, out DateTime dueDate))
        {
            var borrower = new Borrower(borrowerName, borrowerEmail);
            var receipt = _checkoutService.BorrowItem(itemId, borrower, DateTime.Now, dueDate);
            Console.WriteLine(receipt.message);
        }
        else
        {
            Console.WriteLine("Invalid date format.");
        }
    }
    
    public void ReturnItem()
    {
        Console.WriteLine("=== Return Item ===");
            
        Console.Write("Enter item ID: ");
        var itemId = Console.ReadLine();
            
        var receipt = _checkoutService.ReturnItem(itemId);
        Console.WriteLine(receipt.message);
    }
    
    public void ShowItemsDueSoon()
    {
        Console.WriteLine("=== Items Due Soon (Next 24 hours) ===");
        var dueSoon = _checkoutService.FindDueSoon(TimeSpan.FromHours(24));
            
        if (dueSoon.Count == 0)
        {
            Console.WriteLine("No items due soon.");
            return;
        }

        foreach (var record in dueSoon)
        {
            Console.WriteLine($"- {record.itemId} | {record.borrower.Name} | {record.borrower.Email} " +
                              $"| Due: {record.dueDate:yyyy-MM-dd}");
        }
    }
    
    public void ShowOverdueItems()
        {
            Console.WriteLine("=== Overdue Items ===");
            var overdue = _checkoutService.FindOverdue();
            
            if (!overdue.Any())
            {
                Console.WriteLine("No overdue items.");
                return;
            }

            foreach (var record in overdue)
            {
                Console.WriteLine($"- {record.itemId} | {record.borrower.Name} | {record.borrower.Email} " +
                                  $"| Due: {record.dueDate:yyyy-MM-dd}");
            }
        }

        public void MarkItemAsLost()
        {
            Console.WriteLine("=== Mark Item as Lost ===");
            
            Console.Write("Enter item ID: ");
            var itemId = Console.ReadLine();
            
            _checkoutService.MarkLost(itemId);
            Console.WriteLine($"Item {itemId} marked as lost.");
        }
    }