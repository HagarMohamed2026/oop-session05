public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }

    public override string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is Ready.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
