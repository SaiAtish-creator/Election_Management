using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IO;
using static System.Collections.Specialized.BitVector32;

namespace ElectionManagementSystem.Datas
{
    public class ElectionDbContext
    {
        using Microsoft.EntityFrameworkCore;

public class ElectionDbContext : DbContext
    {
        public ElectionDbContext(DbContextOptions<ElectionDbContext> options)
            : base(options)
        {
        }

        // ========================
        // DbSets
        // ========================

        public DbSet<State> States { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Constituency> Constituencies { get; set; }
        public DbSet<PollingStation> PollingStations { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Voter> Voters { get; set; }
        public DbSet<ElectionOfficial> ElectionOfficials { get; set; }

        public DbSet<Party> Parties { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<CandidateConstituency> CandidateConstituencies { get; set; }

        public DbSet<Election> Elections { get; set; }
        public DbSet<ElectionPhase> ElectionPhases { get; set; }

        public DbSet<VoteSession> VoteSessions { get; set; }
        public DbSet<Vote> Votes { get; set; }

        public DbSet<ConstituencyResult> ConstituencyResults { get; set; }
        public DbSet<PartyResult> PartyResults { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        // ========================
        // Model Configuration
        // ========================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ------------------------
            // State -> District (1:N)
            // ------------------------
            modelBuilder.Entity<District>()
                .HasOne(d => d.State)
                .WithMany(s => s.Districts)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<State>()
                .HasIndex(s => s.Code)
                .IsUnique();

            // ------------------------
            // District -> Constituency (1:N)
            // ------------------------
            modelBuilder.Entity<Constituency>()
                .HasOne(c => c.District)
                .WithMany(d => d.Constituencies)
                .HasForeignKey(c => c.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            // ------------------------
            // Constituency -> PollingStation (1:N)
            // ------------------------
            modelBuilder.Entity<PollingStation>()
                .HasOne(p => p.Constituency)
                .WithMany(c => c.PollingStations)
                .HasForeignKey(p => p.ConstituencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PollingStation>()
                .HasIndex(p => p.StationCode)
                .IsUnique();

            // ------------------------
            // Role -> User (1:N)
            // ------------------------
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ------------------------
            // User -> Voter (1:1)
            // ------------------------
            modelBuilder.Entity<Voter>()
                .HasOne(v => v.User)
                .WithOne(u => u.Voter)
                .HasForeignKey<Voter>(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Voter>()
                .HasIndex(v => v.VoterIdNumber)
                .IsUnique();

            // ------------------------
            // User -> ElectionOfficial (1:1)
            // ------------------------
            modelBuilder.Entity<ElectionOfficial>()
                .HasOne(eo => eo.User)
                .WithOne(u => u.ElectionOfficial)
                .HasForeignKey<ElectionOfficial>(eo => eo.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ------------------------
            // Voter -> Constituency / PollingStation (N:1)
            // ------------------------
            modelBuilder.Entity<Voter>()
                .HasOne(v => v.Constituency)
                .WithMany(c => c.Voters)
                .HasForeignKey(v => v.ConstituencyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Voter>()
                .HasOne(v => v.PollingStation)
                .WithMany(p => p.Voters)
                .HasForeignKey(v => v.PollingStationId)
                .OnDelete(DeleteBehavior.Restrict);

            // ------------------------
            // Party -> Candidate (1:N)
            // ------------------------
            modelBuilder.Entity<Candidate>()
                .HasOne(c => c.Party)
                .WithMany(p => p.Candidates)
                .HasForeignKey(c => c.PartyId)
                .OnDelete(DeleteBehavior.Restrict);

            // ------------------------
            // Election -> ElectionPhase (1:N)
            // ------------------------
            modelBuilder.Entity<ElectionPhase>()
                .HasOne(ep => ep.Election)
                .WithMany(e => e.ElectionPhases)
                .HasForeignKey(ep => ep.ElectionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ------------------------
            // CandidateConstituency (JOIN TABLE)
            // Candidate <-> Constituency <-> Election
            // ------------------------
            modelBuilder.Entity<CandidateConstituency>()
                .HasOne(cc => cc.Candidate)
                .WithMany(c => c.CandidateConstituencies)
                .HasForeignKey(cc => cc.CandidateId);

            modelBuilder.Entity<CandidateConstituency>()
                .HasOne(cc => cc.Constituency)
                .WithMany(c => c.CandidateConstituencies)
                .HasForeignKey(cc => cc.ConstituencyId);

            modelBuilder.Entity<CandidateConstituency>()
                .HasOne(cc => cc.Election)
                .WithMany(e => e.CandidateConstituencies)
                .HasForeignKey(cc => cc.ElectionId);

            modelBuilder.Entity<CandidateConstituency>()
                .HasIndex(cc => new { cc.CandidateId, cc.ConstituencyId, cc.ElectionId })
                .IsUnique();

            // ------------------------
            // VoteSession
            // ------------------------
            modelBuilder.Entity<VoteSession>()
                .HasOne(vs => vs.Voter)
                .WithMany(v => v.VoteSessions)
                .HasForeignKey(vs => vs.VoterId);

            modelBuilder.Entity<VoteSession>()
                .HasOne(vs => vs.Election)
                .WithMany(e => e.VoteSessions)
                .HasForeignKey(vs => vs.ElectionId);

            modelBuilder.Entity<VoteSession>()
                .HasOne(vs => vs.ElectionPhase)
                .WithMany(ep => ep.VoteSessions)
                .HasForeignKey(vs => vs.ElectionPhaseId);

            modelBuilder.Entity<VoteSession>()
                .HasIndex(vs => new { vs.VoterId, vs.ElectionId })
                .IsUnique(); // prevents double voting

            // ------------------------
            // Vote (1:1 with VoteSession)
            // ------------------------
            modelBuilder.Entity<Vote>()
                .HasOne(v => v.VoteSession)
                .WithOne(vs => vs.Vote)
                .HasForeignKey<Vote>(v => v.VoteSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Vote>()
                .HasOne(v => v.Candidate)
                .WithMany(c => c.Votes)
                .HasForeignKey(v => v.CandidateId);

            modelBuilder.Entity<Vote>()
                .HasOne(v => v.PollingStation)
                .WithMany(p => p.Votes)
                .HasForeignKey(v => v.PollingStationId);

            // ------------------------
            // ConstituencyResult
            // ------------------------
            modelBuilder.Entity<ConstituencyResult>()
                .HasOne(cr => cr.Election)
                .WithMany(e => e.ConstituencyResults)
                .HasForeignKey(cr => cr.ElectionId);

            modelBuilder.Entity<ConstituencyResult>()
                .HasOne(cr => cr.Constituency)
                .WithMany()
                .HasForeignKey(cr => cr.ConstituencyId);

            // ------------------------
            // PartyResult
            // ------------------------
            modelBuilder.Entity<PartyResult>()
                .HasOne(pr => pr.Election)
                .WithMany(e => e.PartyResults)
                .HasForeignKey(pr => pr.ElectionId);

            modelBuilder.Entity<PartyResult>()
                .HasOne(pr => pr.Party)
                .WithMany(p => p.PartyResults)
                .HasForeignKey(pr => pr.PartyId);

            // ------------------------
            // AuditLog
            // ------------------------
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId);
        }
    }

}
}
