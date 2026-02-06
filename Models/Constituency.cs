using ElectionManagementSystem.Models;

public class Constituency : BaseEntity
{
    public string Name { get; set; }
    public string Type { get; set; }          // LOK_SABHA / ASSEMBLY
    public string ReservedType { get; set; }  // GENERAL / SC / ST

    public int DistrictId { get; set; }
    public District District { get; set; }

    public ICollection<PollingStation> PollingStations { get; set; }
}
