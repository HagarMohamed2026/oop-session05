public abstract partial class Shipment : ITrackable
{
    public string TrackingStatus { get; protected set; } = "In Transit";

    public virtual string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is " + TrackingStatus + ".";
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
            return;

        TrackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    partial void OnTrackingStatusChanged(string newStatus);
}
