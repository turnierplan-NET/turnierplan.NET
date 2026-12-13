using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Turnierplan.Server.Domain.Tournaments;

namespace Turnierplan.Server.Infrastructure.Database.EntityTypeConfigurations;

internal sealed class GroupParticipantEntityTypeConfiguration : IEntityTypeConfiguration<GroupParticipant>
{
    public void Configure(EntityTypeBuilder<GroupParticipant> builder)
    {
        builder.ToTable("group_participant", TurnierplanContext.Schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.OrderIndex)
            .IsRequired();

        builder.Property(x => x.Priority)
            .IsRequired();

        builder.Ignore(x => x.CoreGroupParticipant);

        builder.HasOne(x => x.Group)
            .WithMany(x => x.Participants)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(x => x.Team)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
