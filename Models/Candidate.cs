using ElectionManagementSystem.Models;

public class Candidate : BaseEntity
{
    public string FullName { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }

    public int PartyId { get; set; }
    public Party Party { get; set; }
}
