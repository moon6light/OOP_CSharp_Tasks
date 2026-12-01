class Truck : Transport
{
    public Truck() : base("Вантажівка") { }
    public override double CalculateCost(Order order) => 100 + 15 * order.Distance + 5 * order.Weight;
    public override bool CanTake(Order order) => base.CanTake(order) && order.Weight <= 2000;
}