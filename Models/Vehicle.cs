public class Vehicle
{
    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public string VehicleNumber { get; set; }

    public string Company { get; set; }

    public string Model { get; set; }

    public string FuelType { get; set; }

    public Customer Customer { get; set; }
}