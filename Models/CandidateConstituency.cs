using ElectionManagementSystem.Models;

public class CandidateConstituency : BaseEntity
{
    public int CandidateId { get; set; }
    public Candidate Candidate { get; set; }

    public int ConstituencyId { get; set; }
    public Constituency Constituency { get; set; }

    public int ElectionId { get; set; }
    public Election Election { get; set; }
}
