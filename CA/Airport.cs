namespace CA;

public class Airport
{
    public string Name { get; set; }
    public int Id { get; set; }
    public string Location { get; set; }
    public List<Flight> Flights { get; set; }
    // Zodat er per luchthaven kan worden opgezocht welke vluchten er zijn
    
    public override string ToString()
    {
        return $"Name: {Name}";
    }
}