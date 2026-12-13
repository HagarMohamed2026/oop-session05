public abstract partial class Shipment
{
    private static int TotalShipmentsCreated;

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    public Shipment(string trackingCode, string description, decimal weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;

        TotalShipmentsCreated++;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        Weight = newWeight + extraPackingWeight;
    }

    public Shipment CopyShipment()
    {
        return ShallowCopy();
    }

    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();

        if (Destination != null)
        {
            copy.Destination = new DeliveryAddress(
                Destination.City, Destination.Street, Destination.BuildingNumber);
        }

        return copy;
    }

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine("Tracking status changed to: " + newStatus);
    }
}
