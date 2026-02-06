using ElectionManagementSystem.Models;

public class District : BaseEntity
{
    public string Name { get; set; }

    public int StateId { get; set; }
    public State State { get; set; }

    public ICollection<Constituency> Constituencies { get; set; }
}
