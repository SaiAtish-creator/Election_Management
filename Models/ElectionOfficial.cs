using ElectionManagementSystem.Models;

public class ElectionOfficial : BaseEntity
{
    public string Designation { get; set; }  // Presiding Officer, RO

    public int UserId { get; set; }
    public User User { get; set; }

    public int? PollingStationId { get; set; }
    public PollingStation PollingStation { get; set; }

    public int? ConstituencyId { get; set; }
    public Constituency Constituency { get; set; }
}
