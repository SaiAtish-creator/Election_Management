using ElectionManagementSystem.Models;

public class State : BaseEntity
{
    public string Name { get; set; }
    public string Code { get; set; }

    public ICollection<District> Districts { get; set; }
}
