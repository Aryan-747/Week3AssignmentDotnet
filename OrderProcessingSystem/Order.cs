using System.Collections.Generic;

public class Order
{
    // basic variables
    #region 
    public int OrderId { get; private set; }
    public Customer Customer { get; private set; }
    public OrderStatus CurrentStatus { get; private set; }
    private List<OrderItem> items;
    private List<OrderStatusLog> statusHistory;

    public IReadOnlyList<OrderItem> Items => items;
    public IReadOnlyList<OrderStatusLog> StatusHistory => statusHistory;
    #endregion

    // Paratmeterized Constructor
    public Order(int orderId, Customer customer)
    {
        OrderId = orderId;
        Customer = customer;
        CurrentStatus = OrderStatus.Created;

        items = new List<OrderItem>();
        statusHistory = new List<OrderStatusLog>();
    }

    // Adds Item to list
    public void AddItem(OrderItem item)
    {
        items.Add(item);
    }

    // Method for calculation of total amount
    public decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in items)
        {
            total += item.GetTotal();
        }
        return total;
    }

    // Business rule validation
    public bool IsValidStatusChange(OrderStatus newStatus)
    {
        #region 
        if (CurrentStatus == OrderStatus.Cancelled)
            return false;

        if (CurrentStatus == OrderStatus.Created && newStatus == OrderStatus.Paid)
            return true;

        if (CurrentStatus == OrderStatus.Paid && newStatus == OrderStatus.Packed)
            return true;

        if (CurrentStatus == OrderStatus.Packed && newStatus == OrderStatus.Shipped)
            return true;

        if (CurrentStatus == OrderStatus.Shipped && newStatus == OrderStatus.Delivered)
            return true;

        if (newStatus == OrderStatus.Cancelled)
            return true;

        return false;
        #endregion
    }

    // changes status
    public void ChangeStatus(OrderStatus newStatus)
    {
        statusHistory.Add(new OrderStatusLog(CurrentStatus, newStatus));
        CurrentStatus = newStatus;
    }
}
