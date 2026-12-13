using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Turnierplan.Server.Domain.Tournaments;
using Turnierplan.Server.Infrastructure.Database.Converters;

namespace Turnierplan.Server.Infrastructure.Database.EntityTypeConfigurations;

internal sealed class TournamentEntityTypeConfiguration : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.ToTable("tournament", TurnierplanContext.Schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.HasOne(x => x.Project)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.Property(x => x.PublicId)
            .HasConversion<PublicIdConverter>();

        builder.HasIndex(x => x.PublicId)
            .IsUnique();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired();

        builder.Property(x => x.Visibility)
            .IsRequired();

        builder.Ignore(x => x.IsPublic);

        builder.Ignore(x => x.CoreTournament);

        // builder.Property(x => x.PublicPageViews)
        //     .IsRequired();
        //
        // builder.OwnsOne(x => x.MatchPlanConfiguration, x =>
        // {
        //     x.ToJson();
        //
        //     x.OwnsOne(y => y.GroupRoundConfig);
        //     x.OwnsOne(y => y.FinalsRoundConfig, y =>
        //     {
        //         y.OwnsMany(z => z.AdditionalPlayoffs);
        //     });
        //     x.OwnsOne(y => y.ScheduleConfig);
        // });
        //
        // builder.OwnsOne(x => x.ComputationConfiguration, x =>
        // {
        //     x.ToJson();
        // });
        //
        // builder.OwnsOne(x => x.PresentationConfiguration, x =>
        // {
        //     x.ToJson();
        //
        //     x.OwnsOne(y => y.Header1);
        //     x.OwnsOne(y => y.Header2);
        // });
        //
        // builder.HasOne<Image>(x => x.PrimaryLogo)
        //     .WithMany()
        //     .OnDelete(DeleteBehavior.SetNull)
        //     .IsRequired(false);
        //
        // builder.HasOne<Image>(x => x.SecondaryLogo)
        //     .WithMany()
        //     .OnDelete(DeleteBehavior.SetNull)
        //     .IsRequired(false);
        //
        // builder.HasOne<Image>(x => x.BannerImage)
        //     .WithMany()
        //     .OnDelete(DeleteBehavior.SetNull)
        //     .IsRequired(false);

        builder.HasMany(x => x.Teams)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(x => x.Groups)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(x => x.Matches)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(x => x.RankingOverwrites)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
