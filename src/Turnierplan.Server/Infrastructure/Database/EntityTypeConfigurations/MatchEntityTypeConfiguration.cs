using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Turnierplan.Server.Domain.Tournaments;

namespace Turnierplan.Server.Infrastructure.Database.EntityTypeConfigurations;

internal sealed class MatchEntityTypeConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("match", TurnierplanContext.Schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.Index)
            .IsRequired();

        builder.Property(x => x.Court)
            .IsRequired();

        builder.Property(x => x.Kickoff);

        builder.Property(x => x.TeamSelectorA)
            .IsRequired();

        builder.Property(x => x.TeamSelectorB)
            .IsRequired();

        builder.Property(x => x.FinalsRound);

        builder.Property(x => x.PlayoffPosition);

        builder.Property(x => x.IsCurrentlyPlaying);

        builder.Property(x => x.ScoreA);

        builder.Property(x => x.ScoreB);

        builder.Property(x => x.OutcomeType);

        builder.Ignore(x => x.CoreMatch);

        builder.HasOne(x => x.Group)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);
    }
}
