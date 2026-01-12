using System;
using System.Collections.Generic;

// Product Statuses
public enum OrderStatus
{
    Created,
    Paid,
    Packed,
    Shipped,
    Delivered,
    Cancelled
}

// Base Product Class
public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

// Base Customer Class
public class Customer
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    // parameterized constructor
    public Customer(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }
}

// Base OrderItem Class
public class OrderItem
{
    public Product Product { get; private set; }
    public int Quantity { get; private set; }

    public OrderItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    // returns total
    public decimal GetTotal()
    {
        return Product.Price * Quantity;
    }
}

// OrderStatusLog
public class OrderStatusLog
{
    public OrderStatus OldStatus { get; private set; }
    public OrderStatus NewStatus { get; private set; }
    public DateTime ChangedAt { get; private set; }

    // Paramterized object constructor
    public OrderStatusLog(OrderStatus oldStatus, OrderStatus newStatus)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangedAt = DateTime.Now;
    }
}
