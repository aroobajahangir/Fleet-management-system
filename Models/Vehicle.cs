namespace FleetMS.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string RegistrationNo { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string FuelType { get; set; }
        public double OdometerKm { get; set; }
        public string Status { get; set; }
        public int? DriverId { get; set; }
    }
}
