using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Products stored in Dictionary for fast lookup
        var products = new Dictionary<int, Product>
        {
            {1, new Product(1, "Laptop", 55000)},
            {2, new Product(2, "Mouse", 700)},
            {3, new Product(3, "Keyboard", 1200)},
            {4, new Product(4, "Headset", 2000)},
            {5, new Product(5, "USB Cable", 300)}
        };

        // Customers
        var customers = new List<Customer>
        {
            new Customer(1, "Amit", "amit@mail.com"),
            new Customer(2, "Riya", "riya@mail.com"),
            new Customer(3, "Karan", "karan@mail.com")
        };

        // Orders
        Order order1 = new Order(101, customers[0]);
        order1.AddItem(new OrderItem(products[1], 1));
        order1.AddItem(new OrderItem(products[2], 2));

        // Service and notifications
        OrderService service = new OrderService();
        CustomerNotification customerNotify = new CustomerNotification();
        LogisticsNotification logisticsNotify = new LogisticsNotification();

        service.StatusChanged += customerNotify.NotifyCustomer;
        service.StatusChanged += logisticsNotify.NotifyLogistics;

        // Invalid transition
        service.UpdateOrderStatus(order1, OrderStatus.Shipped);

        // Valid workflow
        service.UpdateOrderStatus(order1, OrderStatus.Paid);
        service.UpdateOrderStatus(order1, OrderStatus.Packed);
        service.UpdateOrderStatus(order1, OrderStatus.Shipped);
        service.UpdateOrderStatus(order1, OrderStatus.Delivered);

        // Print final report
        Console.WriteLine("\n===== ORDER SUMMARY =====");
        Console.WriteLine($"Order ID: {order1.OrderId}");
        Console.WriteLine($"Customer: {order1.Customer.Name}");
        Console.WriteLine($"Total Amount: {order1.CalculateTotal()}");
        Console.WriteLine($"Current Status: {order1.CurrentStatus}");

        Console.WriteLine("\nStatus History:");
        foreach (var log in order1.StatusHistory)
        {
            Console.WriteLine($"{log.ChangedAt} : {log.OldStatus} → {log.NewStatus}");
        }

        Console.ReadLine(); // Prevents termination
    }
}
