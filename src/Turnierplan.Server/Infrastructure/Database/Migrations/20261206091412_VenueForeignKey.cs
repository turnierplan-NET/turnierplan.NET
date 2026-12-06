using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turnierplan.Server.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261206091412_VenueForeignKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_venue_organization_organization_id",
            schema: "turnierplan_v2",
            table: "venue");

        migrationBuilder.AddForeignKey(
            name: "fk_venue_organization_organization_id",
            schema: "turnierplan_v2",
            table: "venue",
            column: "organization_id",
            principalSchema: "turnierplan_v2",
            principalTable: "organization",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_venue_organization_organization_id",
            schema: "turnierplan_v2",
            table: "venue");

        migrationBuilder.AddForeignKey(
            name: "fk_venue_organization_organization_id",
            schema: "turnierplan_v2",
            table: "venue",
            column: "organization_id",
            principalSchema: "turnierplan_v2",
            principalTable: "organization",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}
