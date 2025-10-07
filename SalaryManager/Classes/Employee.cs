namespace SalaryManager.Classes;

public class Employee
{
    private string _name;
    private string _role;
    private string _level;
    private int _salary;
    public string Name
    {
        get => _name;
        private set => _name = value;
    }
    public int Salary
    {
        get => _salary;
        set
        {
            _salary = value;
            if (_level.Equals("senior"))
            {
                _salary = (int)Math.Ceiling(_salary * 1.15);
            } else if (_level.Equals("junior"))
            {
                _salary = (int)Math.Ceiling(_salary * 0.85);
            }
        }
    }
    public static int Count = 0;

    public Employee(string name, string role, string level, int salary)
    {
        _role = role;
        _level = level;
        Name = name;
        Salary = salary;
        Count++;
    }
    
    public override string ToString()
    {
        return $"Name: {Name}, Role: {_role}, Employment Level: {_level}, Salary: {Salary}";
    }
}