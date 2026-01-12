using System;

// Delegate for order status change
public delegate void OrderStatusChangedHandler(
    Order order,
    OrderStatus oldStatus,
    OrderStatus newStatus
);

// Handles order workflow
public class OrderService
{
    public OrderStatusChangedHandler StatusChanged;

    public void UpdateOrderStatus(Order order, OrderStatus newStatus)
    {
        if (!order.IsValidStatusChange(newStatus))
        {
            Console.WriteLine($"❌ Invalid status change: {order.CurrentStatus} → {newStatus} for Order #{order.OrderId}");
            return;
        }

        OrderStatus oldStatus = order.CurrentStatus;
        order.ChangeStatus(newStatus);

        Console.WriteLine($"✔ Order #{order.OrderId} status updated: {oldStatus} → {newStatus}");

        // Multicast delegate call
        StatusChanged?.Invoke(order, oldStatus, newStatus);
    }
}

// Customer notification
public class CustomerNotification
{
    public void NotifyCustomer(Order order, OrderStatus oldStatus, OrderStatus newStatus)
    {
        Console.WriteLine($"[Customer Notification] Email sent to {order.Customer.Email} : Status = {newStatus}");
    }
}

// Logistics notification
public class LogisticsNotification
{
    public void NotifyLogistics(Order order, OrderStatus oldStatus, OrderStatus newStatus)
    {
        if (newStatus == OrderStatus.Shipped)
        {
            Console.WriteLine($"[Logistics Notification] Order #{order.OrderId} ready for delivery");
        }
    }
}
