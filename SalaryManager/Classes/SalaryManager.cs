namespace SalaryManager.Classes;

public static class SalaryManager
{
    private static List<Employee> _employees = new();
    private static string[] systemOptions =
    [
        "Add employees",
        "List employees",
        "Set employee salary",
        "Set employee level",
        "Quit"
    ];

    public static void Open()
    {
        bool running = true;

        while (running)
        {  
            int selection = MenuSelection(systemOptions, "Select function");
            switch (selection)
            {
                case 0:
                    Add();
                    break;
                case 1:
                    ListEmployees();
                    break;
                case 2:
                    //SetSalary();
                    break;
                case 3:
                    //SetLevel();
                    break;
                
            }
            
        }
    }
    
    public static void Add()
    {
        List<Employee> newEmployees = new();
        bool adding = true;
        while (adding)
        {
            Console.WriteLine("Adding employees, enter nothing when finished");
            Console.Write("Enter name: ");
            string? name = Console.ReadLine();
            if (name.Equals("") || name.Length < 5)
            {
                adding = false;
            }

            Console.Write("Enter role: ");
            string? role = Console.ReadLine();

            Console.Write("Enter employee level [junior, mid, senior]");
            string? level = Console.ReadLine();

            Console.Write("Enter base salary:");
            int salary = ValidInteger("salary");
            newEmployees.Add(new Employee(name, role, level, salary));
        }
        _employees.AddRange(newEmployees);
    }
    
    public static void ListEmployees()
    {
        if (Employee.Count == 0)
        {
            Console.WriteLine("There are no employees stored in the system yet.");
            return;
        }
        Console.WriteLine($"{Employee.Count} employees:");
        for (int i = 1; i > _employees.Count; i++)
        {
            Console.WriteLine($"{i}. {_employees[i]}");
        }
    }

    public static int MenuSelection(string[] menuOptions, string menuTitle)
    {
        ConsoleKeyInfo keyPressed;
        int currentIndex = 0;
        do
        {
            Console.Clear();
            Console.WriteLine($"{menuTitle} [Press Enter to Select]:");
            for (int i = 0; i < menuOptions.Length; i++)
            {
                if (i == currentIndex)
                {
                    Console.Write(">");
                }
                else
                {
                    Console.Write(" ");
                }

                Console.WriteLine(menuOptions[i]);
            }

            keyPressed = Console.ReadKey(true);

            switch (keyPressed.Key)
            {
                case ConsoleKey.UpArrow:
                    currentIndex = (currentIndex == 0) ? menuOptions.Length - 1 : currentIndex - 1;
                    break;
                case ConsoleKey.DownArrow:
                    currentIndex = (currentIndex == menuOptions.Length - 1) ? 0 : currentIndex + 1;
                    break;
            }
        } while (keyPressed.Key != ConsoleKey.Enter);
        
        return currentIndex;
    }

    public static int ValidInteger()
    {
        return ValidInteger("integer");
    }
    private static int ValidInteger(string type)
    {
        bool valid = false;
        int validInteger = 0;
        do
        {
            Console.Write($"Enter {type}");
            valid = int.TryParse(Console.ReadLine(), out validInteger);
            if (validInteger == 0)
            {
                Console.WriteLine("Please enter a valid integer...");
                Console.Clear();
            }
        } while (!valid);
        return validInteger;
    }
}