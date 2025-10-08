namespace SalaryManager.Classes;

public static class SalaryManagement
{
    private static List<Employee> _employees = new();
    private static string[] systemOptions =
    [
        "Add employees",
        "List employees",
        "Search for individual employee",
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
                    ListEmployees(_employees);
                    break;
                case 2:
                    Console.Write("Enter employees first and last name: ");
                    string? name = Console.ReadLine();
                    SearchEmployee(_employees, name);
                    break;
                case 3:
                    //SetSalary();
                    break;
                case 4:
                    //SetLevel();
                    break;
                case 5:
                    running = false;
                    break;
            }
            Console.Write("Press any key to continue...");
            Console.ReadKey(true);
        }
    }

    public static void Add()
    {
        List<Employee> newEmployees = new();
        bool adding = true;
        while (adding)
        {
            Console.WriteLine("Adding employees, enter nothing when finished");
            
            Console.Write("Enter first name: ");
            string? firstName = Console.ReadLine();
            if ((string.IsNullOrEmpty(firstName) || firstName.Length < 2))
            {
                adding = false;
            }
            else
            {
                Console.Write("Enter last name: ");
                string? lastName = Console.ReadLine();

                Console.Write("Enter role: ");
                string? role = Console.ReadLine();
                
                Console.Write("Enter employee level [Junior, Mid, Senior]: ");
                string? level = Console.ReadLine();
                
                // Infer Title case
                string[] processedStrings = [firstName, lastName, role, level];
                for (int i = 0; i < processedStrings.Length; i++)
                {
                    processedStrings[i] = $"{char.ToUpper(processedStrings[i][0]) + processedStrings[i].Substring(1).ToLower()}";
                }

                int salary = ValidInteger("salary");
                newEmployees.Add(new Employee($"{processedStrings[0]} {processedStrings[1]}", processedStrings[2], processedStrings[3], salary));
            }
        }
        _employees.AddRange(newEmployees);
        if (newEmployees.Count > 0) Console.WriteLine($"Added {Employee.Count} employees:");
        ListEmployees(newEmployees);
    }
    
    public static void ListEmployees(List<Employee> employees)
    {
        if (Employee.Count == 0)
        {
            Console.WriteLine("There are no employees stored in the system yet.");
        }
        for (int i = 0; i < employees.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {employees[i]}");
        }
    }

    public static Employee SearchEmployee(List<Employee> employees, string name)
    {
        foreach (Employee employee in _employees)
        {
            if (employee.Name.Contains(name))
            {
                return employee;
            }
        }
        Console.WriteLine($"Employee with name {name} was not found");
        Employee notFound = null;
        return notFound;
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