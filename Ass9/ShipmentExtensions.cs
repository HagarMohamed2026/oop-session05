public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        string type = shipment.ShipmentType.Replace(" Shipment", "");

        return shipment.TrackingCode + " | " + type + " | " +
               shipment.Weight + " KG | " + shipment.TrackingStatus;
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return shipment.TrackingStatus == "Delivered";
    }
}
