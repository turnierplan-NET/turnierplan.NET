using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Turnierplan.Server.Domain.Tournaments;

namespace Turnierplan.Server.Infrastructure.Database.EntityTypeConfigurations;

internal sealed class GroupEntityTypeConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable("group", TurnierplanContext.Schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.AlphabeticalId)
            .IsRequired();

        builder.Property(x => x.DisplayName);

        builder.Ignore(x => x.CoreGroup);
    }
}
