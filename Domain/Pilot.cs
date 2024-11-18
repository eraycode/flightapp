namespace FlightManagement.BL.Domain;

public class Pilot
{
    public int PilotId { get; set; }
    public string Name { get; private set; }
    public int Age { get; private set; }
    public decimal? FlightHours { get; private set; }

    public Pilot(int pilotId, string name, int age, decimal? flightHours)
    {
        PilotId = pilotId;
        Name = name;
        Age = age;
        FlightHours = flightHours;
    }
    
    public override string ToString()
    {
        return $"Id: {PilotId}\nName: {Name}\nAge: {Age}\nFlightHours: {FlightHours}";
    }

}