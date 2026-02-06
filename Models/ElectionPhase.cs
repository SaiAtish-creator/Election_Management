using ElectionManagementSystem.Models;

public class ElectionPhase : BaseEntity
{
    public int PhaseNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int ElectionId { get; set; }
    public Election Election { get; set; }
}
