class Car : Transport
{
    public Car() : base("Авто") { }
    public override double CalculateCost(Order order) => 50 + 10 * order.Distance + 2 * order.Weight;
    public override bool CanTake(Order order) => base.CanTake(order) && order.Weight <= 200;
}
