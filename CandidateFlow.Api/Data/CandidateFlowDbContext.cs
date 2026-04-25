using CandidateFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CandidateFlow.Api.Data;

public sealed class CandidateFlowDbContext : DbContext
{
    public CandidateFlowDbContext(DbContextOptions<CandidateFlowDbContext> options) : base(options)
    {
    }

    public DbSet<Candidate> Candidates => Set<Candidate>();

    public DbSet<CandidateComment> CandidateComments => Set<CandidateComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(candidate => candidate.Id);

            entity.Property(candidate => candidate.FullName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(candidate => candidate.Email)
                .HasMaxLength(120)
                .IsRequired();

            entity.HasIndex(candidate => candidate.Email)
                .IsUnique();

            entity.Property(candidate => candidate.Telegram)
                .HasMaxLength(50);

            entity.Property(candidate => candidate.Vacancy)
                .HasMaxLength(120);

            entity.Property(candidate => candidate.Stage)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.HasMany(candidate => candidate.Comments)
                .WithOne(comment => comment.Candidate)
                .HasForeignKey(comment => comment.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CandidateComment>(entity =>
        {
            entity.HasKey(comment => comment.Id);

            entity.Property(comment => comment.Text)
                .HasMaxLength(1000)
                .IsRequired();
        });
    }
}
