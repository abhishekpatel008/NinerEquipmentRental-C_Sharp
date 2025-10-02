namespace ITCS_3112_Lab_1_Checkout;

class Program
{
    private static ICheckOutService _checkOutService;
    private static ICatalog _catalog;
    private static IRepository _repository;
    private static MenuHandler _menuHandler;

    private static void InitializeSampleData(InMemoryRepository repository)
    {
        var sampleItems = new[]
        {
            new Item("LPT001", "Dell Laptop", Category.Laptop, Condition.Good, ItemStatus.AVAILABLE),
            new Item("LPT002", "HP Laptop", Category.Laptop, Condition.New, ItemStatus.AVAILABLE),
            new Item("VR001", "Oculus Rift", Category.VR_Headset, Condition.Good, ItemStatus.AVAILABLE),
            new Item("CALC001", "TI-84 Plus", Category.Calculator, Condition.Fair, ItemStatus.CHECKED_OUT),
            new Item("TAB001", "iPad Pro", Category.Tablet, Condition.New, ItemStatus.AVAILABLE),
            new Item("CAM023", "Logitech C002", Category.Camera, Condition.New, ItemStatus.AVAILABLE)
        };

        foreach (var item in sampleItems)
        {
            repository.SaveItem(item);
        }
    }

    private static void InitilizeServices()
    {
        var repository = new InMemoryRepository();
        var policy = new DefaultPolicy();
        var notifier = new LogNotifier();
        var clock = new SystemClock();
        
        _checkOutService = new DefaultCheckOutService(repository, policy, notifier, clock);
        _catalog = _checkOutService.GetCatalog();
        _repository = repository;
        
        InitializeSampleData(repository);
        
        _menuHandler = new MenuHandler(_catalog, _checkOutService, _repository);
    }

    static void Menu()
    {
        while (true)
        {
            //Console.Clear();
            Console.WriteLine("Welcome to the Equipment Checkout System!");
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1) Add items to inventory");
            Console.WriteLine("2) List available items");
            Console.WriteLine("3) List unavailable items");
            Console.WriteLine("4) Check out item");
            Console.WriteLine("5) Return item");
            Console.WriteLine("6) Show items due soon");
            Console.WriteLine("7) Show overdue items");
            Console.WriteLine("8) Mark item as lost");
            Console.WriteLine("0) Exit");
            Console.Write("Enter your choice: ");
            
            var choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    _menuHandler.AddItemToInventory();
                    break;
                case "2":
                    _menuHandler.ListAvailableItems();
                    break;
                case "3":
                    _menuHandler.ListUnavailableItems();
                    break;
                case "4":
                    _menuHandler.CheckoutItem();
                    break;
                case "5":
                    _menuHandler.ReturnItem();
                    break;
                case "6":
                    _menuHandler.ShowItemsDueSoon();
                    break;
                case "7":
                    _menuHandler.ShowOverdueItems();
                    break;
                case "8":
                    _menuHandler.MarkItemAsLost();
                    break;
                case "0":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
    
    static void Main(string[] args)
    {
       InitilizeServices();
       Menu();
    }
}