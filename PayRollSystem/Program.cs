using System;
using System.Collections.Generic;

namespace PayRollSystem
{
    // Delegate used for salary processed notification
    // It will notify HR and Finance after every salary calculation
    delegate void SalaryProcessedHandler(Employee emp, PaySlip slip);

    // Base Class
    abstract class Employee
    {
        // Encapsulated fields
        public int EmployeeId { get; private set; }
        public string Name { get; private set; }
        public string EmployeeType { get; protected set; }

        protected double BaseSalary; // Variable storing base salary

        // Parameterized Constructor
        public Employee(int id, string name, double baseSalary)
        {
            if (baseSalary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }

            EmployeeId = id;
            Name = name;
            BaseSalary = baseSalary;
        }

        // Polymorphic method
        public abstract PaySlip CalculateSalary();
    }

    // Employee data set
    static class EmployeeDataStore
    {
    // Static list to hold all employees in memory
    private static List<Employee> employees = new List<Employee>(); // Additional Employees can be directly added into this.

    // Static method to add employee to the list
    public static void AddEmployee(Employee emp)
    {
        // Employee cannot be null
        if (emp == null)
        {
            Console.WriteLine("Cannot add a null employee.");
            return;
        }

        employees.Add(emp);
        Console.WriteLine($"Employee added: {emp.EmployeeId} - {emp.Name}");
    }
    
    // Static method to return all employees.
    public static List<Employee> GetAllEmployees()
    {
        return employees;
    }

    }

    // Full Time Employee
    class FullTimeEmployee : Employee
    {
        // Parametrized Constructor
        public FullTimeEmployee(int id, string name, double salary) : base(id, name, salary)
        {
            EmployeeType = "Full-Time";
        }

        // Overriding Polymorphic Method.
        public override PaySlip CalculateSalary()
        {
            double tax = BaseSalary * 0.10;       // 10% tax
            double insurance = BaseSalary * 0.05; // 5% insurance
            double deductions = tax + insurance; // Deductions (tax+ins)
            double net = BaseSalary - deductions; // net (Base Sal - Deductions)

            return new PaySlip(EmployeeId, Name, EmployeeType, BaseSalary, deductions, net); // returns payslip object
        }
    }

    // Contract Employee Class
    class ContractEmployee : Employee
    {
        // Paramterized Constructor
        public ContractEmployee(int id, string name, double salary) : base(id, name, salary)
        {
            EmployeeType = "Contract";
        }
        
        public override PaySlip CalculateSalary()
        {
            double deduction = BaseSalary * 0.08; // Flat 8% deduction
            double net = BaseSalary - deduction;

            return new PaySlip(EmployeeId, Name, EmployeeType, BaseSalary, deduction, net); // returns payslip object
        }
    }

    // Payslip Class
    class PaySlip
    {
        // Variables storing details
        public int EmployeeId { get; }
        public string EmployeeName { get; }
        public string EmployeeType { get; }
        public double GrossSalary { get; }
        public double Deductions { get; }
        public double NetSalary { get; }

        // Parameterized Constructor of Payslip Object
        public PaySlip(int id, string name, string type, double gross, double deductions, double net)
        {
            EmployeeId = id;
            EmployeeName = name;
            EmployeeType = type;
            GrossSalary = gross;
            Deductions = deductions;
            NetSalary = net;
        }
    }

    // PayrollProcessor Class
    class PayrollProcessor
    {
        public SalaryProcessedHandler SalaryProcessed; // Multicast delegate

        // Function returns salary slips of employees
        public List<PaySlip> ProcessPayroll(List<Employee> employees)
        {
            List<PaySlip> slips = new List<PaySlip>();

            foreach (Employee emp in employees)
            {
                PaySlip slip = emp.CalculateSalary();
                slips.Add(slip);

                // Notify HR and Finance (Delegate called)
                SalaryProcessed?.Invoke(emp, slip);
            }

            return slips;
        }
    }

    // Notification Service Class (Static for better optimization)
    static class NotificationService
    {
        // Notify HR Function
        public static void NotifyHR(Employee emp, PaySlip slip)
        {
            Console.WriteLine($"[HR] Salary processed for {emp.Name} ({emp.EmployeeType})");
        }

        // Notify Finanance Function
        public static void NotifyFinance(Employee emp, PaySlip slip)
        {
            Console.WriteLine($"[Finance] Net Salary ₹{slip.NetSalary} credited for Employee ID {emp.EmployeeId}");
        }
    }

    // Main Program Class
    class Program
    {
       static void Main(){

        Console.WriteLine("=== Payroll Processing Started ===\n");

        // Employees are hardcoded using a static data store
        // This keeps Main() clean and easy to read
        try
        {
        EmployeeDataStore.AddEmployee(new FullTimeEmployee(1, "Amit", 50000));

        EmployeeDataStore.AddEmployee(new FullTimeEmployee(2, "Neha", 60000));

        EmployeeDataStore.AddEmployee(new ContractEmployee(3, "Rahul", 40000));

        EmployeeDataStore.AddEmployee(new ContractEmployee(4, "Pooja", 45000));

        EmployeeDataStore.AddEmployee(new FullTimeEmployee(5, "Suresh", 55000));

        // Invalid input example to show validation handling
        EmployeeDataStore.AddEmployee(new ContractEmployee(6, "InvalidUser", -20000));
        }
        catch (Exception ex)
        {
        Console.WriteLine("Error while adding employee: " + ex.Message);
        }

        Console.WriteLine("\n=== Employee Data Loaded ===\n");

        // Get employees from the static list
        List<Employee> employees = EmployeeDataStore.GetAllEmployees();

        // Payroll processor object
        PayrollProcessor processor = new PayrollProcessor();

        // Subscribe multiple notification methods to delegate
        processor.SalaryProcessed += NotificationService.NotifyHR;
        processor.SalaryProcessed += NotificationService.NotifyFinance;

        Console.WriteLine("=== Processing Payroll ===\n");

        // Process payroll
        List<PaySlip> payslips = processor.ProcessPayroll(employees);

        Console.WriteLine("\n=== Payroll Details ===");

        double totalPayout = 0;
        int fullTimeCount = 0;
        int contractCount = 0;
        PaySlip highestPaid = null;

        foreach (PaySlip slip in payslips)
        {
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Employee ID : {slip.EmployeeId}");
        Console.WriteLine($"Name        : {slip.EmployeeName}");
        Console.WriteLine($"Type        : {slip.EmployeeType}");
        Console.WriteLine($"Gross Salary: ₹{slip.GrossSalary}");
        Console.WriteLine($"Deductions  : ₹{slip.Deductions}");
        Console.WriteLine($"Net Salary  : ₹{slip.NetSalary}");

        totalPayout += slip.NetSalary;

        if (slip.EmployeeType == "Full-Time")
            fullTimeCount++;
        else
            contractCount++;

        if (highestPaid == null || slip.NetSalary > highestPaid.NetSalary)
            highestPaid = slip;
        }

        Console.WriteLine("\n=== Final Payroll Summary ===");
        Console.WriteLine($"Total Employees Processed : {payslips.Count}");
        Console.WriteLine($"Full-Time Employees       : {fullTimeCount}");
        Console.WriteLine($"Contract Employees        : {contractCount}");
        Console.WriteLine($"Total Salary Payout       : ₹{totalPayout}");
        Console.WriteLine($"Highest Paid Employee     : {highestPaid.EmployeeName} (₹{highestPaid.NetSalary})");

        Console.WriteLine("\n=== Payroll Processing Completed ===");
    }
  }
}
