public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
        TrackingStatus = "Delivered";
    }

    public override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Destination Country : " + DestinationCountry);
        Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
    }

    public override string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs report for " + TrackingCode + " to " + DestinationCountry);
    }
}
