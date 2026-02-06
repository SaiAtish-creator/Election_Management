using ElectionManagementSystem.Models;

public class Vote : BaseEntity
{
    public int VoteSessionId { get; set; }
    public VoteSession VoteSession { get; set; }

    public int CandidateId { get; set; }
    public Candidate Candidate { get; set; }

    public int PollingStationId { get; set; }
    public PollingStation PollingStation { get; set; }
}
