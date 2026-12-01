using System;
using System.Collections.Generic;
using System.Linq;

class DeliveryService
{
    private List<Transport> transports = new List<Transport>();
    private List<Order> activeOrders = new List<Order>();
    private List<Order> history = new List<Order>();

    public void AddTransport(Transport transport) => transports.Add(transport);
    public void AddOrder(Order order) => activeOrders.Add(order);

    public void ShowPrices(Order order)
    {
        Console.WriteLine($"\nВартість доставки замовлення #{order.Number} ({order.Description}):");
        foreach (Transport transport in transports)
        {
            if (transport.CanTake(order))
                Console.WriteLine($"- {transport.Name}: {transport.CalculateCost(order):F2} грн");
            else
                Console.WriteLine($"- {transport.Name}: не може виконати це замовлення");
        }
    }

    public void AssignOrder(int orderNumber, Transport transport)
    {
        Order? order = activeOrders.FirstOrDefault(o => o.Number == orderNumber && !o.IsDelivered);
        if (order == null) { Console.WriteLine($"Замовлення #{orderNumber} не знайдено."); return; }
        if (transport.IsBusy) { Console.WriteLine($"{transport.Name} зайнятий."); return; }
        if (!transport.CanTake(order)) { Console.WriteLine($"{transport.Name} не може взяти замовлення."); return; }

        transport.IsBusy = true;
        transport.CurrentOrder = order;
        Console.WriteLine($"Замовлення #{orderNumber} призначено на {transport.Name}.");
    }

    public void DeliverOrder(int orderNumber, IPaymentMethod payment)
    {
        Order? order = activeOrders.FirstOrDefault(o => o.Number == orderNumber);
        if (order == null) return;
        Transport? transport = transports.FirstOrDefault(t => t.CurrentOrder == order);
        if (transport == null) return;

        payment.Pay(transport.CalculateCost(order));
        order.IsDelivered = true;
        transport.IsBusy = false;
        transport.CurrentOrder = null;

        activeOrders.Remove(order);
        history.Add(order);
    }

    public void ShowActiveOrders()
    {
        Console.WriteLine("\n--- Активні замовлення ---");
        foreach (var order in activeOrders)
        {
            Transport? t = transports.FirstOrDefault(tr => tr.CurrentOrder == order);
            Console.WriteLine($"#{order.Number} — {(t != null ? t.Name : "очікує")}");
        }
    }

    public void ShowHistory()
    {
        Console.WriteLine("\n--- Історія ---");
        foreach (var order in history)
            Console.WriteLine($"#{order.Number} доставлено");
    }
}