using ElectionManagementSystem.Models;

public class VoteSession : BaseEntity
{
    public bool HasVoted { get; set; }

    public int VoterId { get; set; }
    public Voter Voter { get; set; }

    public int ElectionId { get; set; }
    public Election Election { get; set; }

    public int ElectionPhaseId { get; set; }
    public ElectionPhase ElectionPhase { get; set; }
}
