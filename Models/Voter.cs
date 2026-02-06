using ElectionManagementSystem.Models;

public class Voter : BaseEntity
{
    public string VoterIdNumber { get; set; }
    public string FullName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string Address { get; set; }
    public bool IsVerified { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public int ConstituencyId { get; set; }
    public Constituency Constituency { get; set; }

    public int PollingStationId { get; set; }
    public PollingStation PollingStation { get; set; }
}
