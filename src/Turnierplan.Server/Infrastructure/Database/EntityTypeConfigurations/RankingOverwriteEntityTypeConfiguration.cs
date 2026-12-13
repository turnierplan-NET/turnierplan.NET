using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Turnierplan.Server.Domain.Tournaments;

namespace Turnierplan.Server.Infrastructure.Database.EntityTypeConfigurations;

internal sealed class RankingOverwriteEntityTypeConfiguration : IEntityTypeConfiguration<RankingOverwrite>
{
    public void Configure(EntityTypeBuilder<RankingOverwrite> builder)
    {
        builder.ToTable("ranking_overwrite", TurnierplanContext.Schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.PlacementRank)
            .IsRequired();

        builder.Property(x => x.HideRanking)
            .IsRequired();

        builder.Ignore(x => x.CoreRankingOverwrite);

        builder.HasOne(x => x.AssignTeam)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
