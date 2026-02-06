using ElectionManagementSystem.Models;

public class PartyResult : BaseEntity
{
    public int SeatsWon { get; set; }
    public int TotalVotes { get; set; }

    public int ElectionId { get; set; }
    public Election Election { get; set; }

    public int PartyId { get; set; }
    public Party Party { get; set; }
}
