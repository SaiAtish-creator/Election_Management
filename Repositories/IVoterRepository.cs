namespace ElectionManagementSystem.Implementations
{
    public interface IVoterRepository : IRepository<Voter>
    {
        Task<Voter?> GetByVoterIdAsync(string voterIdNumber);
        Task<bool> HasVotedAsync(int voterId, int electionId);
    }

}
