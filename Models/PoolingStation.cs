using ElectionManagementSystem.Models;

public class PollingStation : BaseEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string StationCode { get; set; }

    public int ConstituencyId { get; set; }
    public Constituency Constituency { get; set; }
}
