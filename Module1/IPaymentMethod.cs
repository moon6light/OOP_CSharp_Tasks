using System;

interface IPaymentMethod
{
    void Pay(double amount);
}

class CardPayment : IPaymentMethod
{
    public void Pay(double amount) => Console.WriteLine($"Оплата карткою: {amount:F2} грн");
}

class CashPayment : IPaymentMethod
{
    public void Pay(double amount) => Console.WriteLine($"Оплата готівкою: {amount:F2} грн");
}