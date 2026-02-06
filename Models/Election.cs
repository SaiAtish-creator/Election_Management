using ElectionManagementSystem.Models;

public class Election : BaseEntity
{
    public string Name { get; set; }
    public string Type { get; set; }      // GENERAL / STATE
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }    // UPCOMING / ONGOING / COMPLETED
}
