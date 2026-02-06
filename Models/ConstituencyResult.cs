using ElectionManagementSystem.Models;

public class ConstituencyResult : BaseEntity
{
    public int TotalVotes { get; set; }

    public int ElectionId { get; set; }
    public Election Election { get; set; }

    public int ConstituencyId { get; set; }
    public Constituency Constituency { get; set; }

    public int WinningCandidateId { get; set; }
    public Candidate WinningCandidate { get; set; }
}
