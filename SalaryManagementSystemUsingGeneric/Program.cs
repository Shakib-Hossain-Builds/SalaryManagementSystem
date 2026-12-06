using System;
using System.Collections.Generic;

namespace SalaryManagementSystem
{
    // ENUM: EMPLOYEE TYPES
    public enum EmployeeType
    {
        Permanent = 1,
        Contract = 2,
        PartTime = 3
    }

    // ABSTRACT PARENT CLASS
    public abstract class Employee
    {
        // ENCAPSULATION: private field with public property
        private double basicSalary;

        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public EmployeeType Type { get; set; }

        public double BasicSalary
        {
            get { return basicSalary; }
            set
            {
                if (value >= 0)
                    basicSalary = value;
                else
                    throw new ArgumentException("Salary cannot be negative.");
            }
        }

        public Employee(int id, string name, EmployeeType type)
        {
            EmployeeId = id;
            EmployeeName = name;
            Type = type;
        }

        // ABSTRACT METHOD: implemented differently by child classes
        public abstract double CalculateSalary();
    }

    // INHERITANCE: PERMANENT EMPLOYEE
    public class PermanentEmployee : Employee
    {
        public double HouseRent { get; set; }
        public double Bonus { get; set; }

        public PermanentEmployee(int id, string name, double basicSalary,
            double houseRent, double bonus)
            : base(id, name, EmployeeType.Permanent)
        {
            BasicSalary = basicSalary;
            HouseRent = houseRent;
            Bonus = bonus;
        }

        public override double CalculateSalary()
        {
            return BasicSalary + HouseRent + Bonus;
        }
    }

    // INHERITANCE: CONTRACT EMPLOYEE
    public class ContractEmployee : Employee
    {
        public double DailyRate { get; set; }
        public int WorkingDays { get; set; }

        public ContractEmployee(int id, string name, double dailyRate, int workingDays)
            : base(id, name, EmployeeType.Contract)
        {
            DailyRate = dailyRate;
            WorkingDays = workingDays;
        }

        public override double CalculateSalary()
        {
            return DailyRate * WorkingDays;
        }
    }

    // INHERITANCE: PART-TIME EMPLOYEE
    public class PartTimeEmployee : Employee
    {
        public double HourlyRate { get; set; }
        public int WorkingHours { get; set; }

        public PartTimeEmployee(int id, string name, double hourlyRate, int workingHours)
            : base(id, name, EmployeeType.PartTime)
        {
            HourlyRate = hourlyRate;
            WorkingHours = workingHours;
        }

        public override double CalculateSalary()
        {
            return HourlyRate * WorkingHours;
        }
    }

    // GENERIC REPOSITORY: T represents Employee or a class derived from Employee
    public class GenericRepository<T> where T : Employee
    {
        // Temporary in-memory storage. Data is lost when the program closes.
        private readonly List<T> items = new List<T>();

        // CREATE
        public bool Add(T item)
        {
            if (item == null || GetById(item.EmployeeId) != null)
                return false;

            items.Add(item);
            return true;
        }

        // READ ALL
        public List<T> GetAll()
        {
            return new List<T>(items);
        }

        // READ ONE
        public T GetById(int id)
        {
            foreach (T item in items)
            {
                if (item.EmployeeId == id)
                    return item;
            }
            return null;
        }

        // UPDATE
        public bool Update(int id, T updatedItem)
        {
            if (updatedItem == null)
                return false;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].EmployeeId == id)
                {
                    updatedItem.EmployeeId = id;
                    items[i] = updatedItem;
                    return true;
                }
            }
            return false;
        }

        // DELETE
        public bool Delete(int id)
        {
            T item = GetById(id);
            if (item == null)
                return false;

            items.Remove(item);
            return true;
        }
    }

    // SALARY CALCULATOR CLASS
    public class SalaryCalculator
    {
        public double CalculateTax(double grossSalary)
        {
            return grossSalary * 5 / 100;
        }

        public void DisplaySalary(Employee employee)
        {
            double grossSalary = employee.CalculateSalary();
            double tax = CalculateTax(grossSalary);
            double netSalary = grossSalary - tax;

            Console.WriteLine("\n========== SALARY SLIP ==========");
            Console.WriteLine("Employee ID: " + employee.EmployeeId);
            Console.WriteLine("Employee Name: " + employee.EmployeeName);
            Console.WriteLine("Employee Type: " + employee.Type);
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Gross Salary: " + grossSalary);
            Console.WriteLine("Tax (5%): " + tax);
            Console.WriteLine("Net Salary: " + netSalary);
            Console.WriteLine("=================================");
        }
    }

    // MAIN PROGRAM
    internal class Program
    {
        private static void Main(string[] args)
        {
            GenericRepository<Employee> repository = new GenericRepository<Employee>();

            while (true)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("     SALARY MANAGEMENT SYSTEM");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Add New Employee");
                Console.WriteLine("2. View All Employees");
                Console.WriteLine("3. Search Employee By ID");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Calculate Salary");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter Your Choice: ");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- ADD NEW EMPLOYEE ---");
                        int id = ReadInt("Enter Employee ID: ");

                        if (repository.GetById(id) != null)
                        {
                            Console.WriteLine("Employee ID already exists!");
                            break;
                        }

                        Employee newEmployee = CreateEmployee(id);
                        if (newEmployee != null && repository.Add(newEmployee))
                            Console.WriteLine("Employee added successfully!");
                        break;

                    case 2:
                        Console.WriteLine("\n--- ALL EMPLOYEES ---");
                        List<Employee> allEmployees = repository.GetAll();
                        if (allEmployees.Count == 0)
                            Console.WriteLine("No employees found!");
                        else
                        {
                            foreach (Employee employee in allEmployees)
                                DisplayEmployee(employee);
                            Console.WriteLine("Total Employees: " + allEmployees.Count);
                        }
                        break;

                    case 3:
                        Console.WriteLine("\n--- SEARCH EMPLOYEE ---");
                        Employee foundEmployee = repository.GetById(ReadInt("Enter Employee ID: "));
                        if (foundEmployee != null)
                            DisplayEmployee(foundEmployee);
                        else
                            Console.WriteLine("Employee not found!");
                        break;

                    case 4:
                        Console.WriteLine("\n--- UPDATE EMPLOYEE ---");
                        int updateId = ReadInt("Enter Employee ID to update: ");
                        if (repository.GetById(updateId) == null)
                            Console.WriteLine("Employee not found!");
                        else
                        {
                            Console.WriteLine("Enter Updated Employee Information:");
                            Employee updatedEmployee = CreateEmployee(updateId);
                            if (updatedEmployee != null && repository.Update(updateId, updatedEmployee))
                                Console.WriteLine("Employee updated successfully!");
                        }
                        break;

                    case 5:
                        Console.WriteLine("\n--- DELETE EMPLOYEE ---");
                        if (repository.Delete(ReadInt("Enter Employee ID to delete: ")))
                            Console.WriteLine("Employee deleted successfully!");
                        else
                            Console.WriteLine("Employee not found!");
                        break;

                    case 6:
                        Console.WriteLine("\n--- SALARY CALCULATION ---");
                        Employee salaryEmployee = repository.GetById(ReadInt("Enter Employee ID: "));
                        if (salaryEmployee != null)
                            new SalaryCalculator().DisplaySalary(salaryEmployee);
                        else
                            Console.WriteLine("Employee not found!");
                        break;

                    case 0:
                        Console.WriteLine("\nThank you for using the system!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // CREATE EMPLOYEE OBJECT
        private static Employee CreateEmployee(int id)
        {
            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nSelect Employee Type:");
            Console.WriteLine("1. Permanent Employee");
            Console.WriteLine("2. Contract Employee");
            Console.WriteLine("3. Part-Time Employee");
            int choice = ReadInt("Enter Employee Type: ");

            switch ((EmployeeType)choice)
            {
                case EmployeeType.Permanent:
                    double basic = ReadDouble("Enter Basic Salary: ");
                    double house = ReadDouble("Enter House Rent: ");
                    double bonus = ReadDouble("Enter Bonus: ");
                    return new PermanentEmployee(id, name, basic, house, bonus);

                case EmployeeType.Contract:
                    double dailyRate = ReadDouble("Enter Daily Rate: ");
                    int days = ReadInt("Enter Working Days: ");
                    return new ContractEmployee(id, name, dailyRate, days);

                case EmployeeType.PartTime:
                    double hourlyRate = ReadDouble("Enter Hourly Rate: ");
                    int hours = ReadInt("Enter Working Hours: ");
                    return new PartTimeEmployee(id, name, hourlyRate, hours);

                default:
                    Console.WriteLine("Invalid Employee Type!");
                    return null;
            }
        }

        // DISPLAY EMPLOYEE DETAILS
        private static void DisplayEmployee(Employee employee)
        {
            Console.WriteLine("\n========== EMPLOYEE DETAILS ==========");
            Console.WriteLine("Employee ID: " + employee.EmployeeId);
            Console.WriteLine("Employee Name: " + employee.EmployeeName);
            Console.WriteLine("Employee Type: " + employee.Type);
            Console.WriteLine("Gross Salary: " + employee.CalculateSalary());
            Console.WriteLine("======================================");
        }

        // INPUT HELPERS
        private static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;
                Console.WriteLine("Please enter a valid whole number.");
            }
        }

        private static double ReadDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;
                Console.WriteLine("Please enter a valid non-negative amount.");
            }
        }
    }
}

