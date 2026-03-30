namespace FleetMS.Models
{
    public class Trip
    {
        public int TripId { get; set; }
        public int VehicleId { get; set; }
        public int DriverId { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public double DistanceKm { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Status { get; set; }
    }
}
