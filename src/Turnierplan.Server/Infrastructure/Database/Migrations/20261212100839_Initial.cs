using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Turnierplan.Server.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261212100839_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "turnierplan_v2");

        migrationBuilder.CreateTable(
            name: "api_key",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                public_id = table.Column<long>(type: "bigint", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false),
                secret_hash = table.Column<string>(type: "text", nullable: false),
                expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_api_key", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "organization",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                public_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "user",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                user_name = table.Column<string>(type: "text", nullable: false),
                normalized_user_name = table.Column<string>(type: "text", nullable: false),
                full_name = table.Column<string>(type: "text", nullable: true),
                e_mail = table.Column<string>(type: "text", nullable: true),
                normalized_e_mail = table.Column<string>(type: "text", nullable: true),
                password_hash = table.Column<string>(type: "text", nullable: false),
                is_administrator = table.Column<bool>(type: "boolean", nullable: false),
                allow_create_organization = table.Column<bool>(type: "boolean", nullable: false),
                last_password_change = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                last_login = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                security_stamp = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "api_key_request",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                path = table.Column<string>(type: "text", nullable: false),
                api_key_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_api_key_request", x => x.id);
                table.ForeignKey(
                    name: "fk_api_key_request_api_key_api_key_id",
                    column: x => x.api_key_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "api_key",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "api_key_role_assignment",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                api_key_id = table.Column<long>(type: "bigint", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                principal_kind = table.Column<int>(type: "integer", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_api_key_role_assignment", x => x.id);
                table.ForeignKey(
                    name: "fk_api_key_role_assignment_api_key_api_key_id",
                    column: x => x.api_key_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "api_key",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "organization_role_assignment",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                organization_id = table.Column<long>(type: "bigint", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                principal_kind = table.Column<int>(type: "integer", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_organization_role_assignment", x => x.id);
                table.ForeignKey(
                    name: "fk_organization_role_assignment_organization_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "organization",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "project",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                organization_id = table.Column<long>(type: "bigint", nullable: false),
                public_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_project", x => x.id);
                table.ForeignKey(
                    name: "fk_project_organization_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "organization",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "venue",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                organization_id = table.Column<long>(type: "bigint", nullable: false),
                public_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false),
                address_details = table.Column<List<string>>(type: "text[]", nullable: false),
                external_links = table.Column<List<string>>(type: "text[]", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_venue", x => x.id);
                table.ForeignKey(
                    name: "fk_venue_organization_organization_id",
                    column: x => x.organization_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "organization",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "project_role_assignment",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                project_id = table.Column<long>(type: "bigint", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                principal_kind = table.Column<int>(type: "integer", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_project_role_assignment", x => x.id);
                table.ForeignKey(
                    name: "fk_project_role_assignment_project_project_id",
                    column: x => x.project_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "project",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tournament",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                project_id = table.Column<long>(type: "bigint", nullable: false),
                public_id = table.Column<long>(type: "bigint", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                visibility = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tournament", x => x.id);
                table.ForeignKey(
                    name: "fk_tournament_project_project_id",
                    column: x => x.project_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "project",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "venue_role_assignment",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                venue_id = table.Column<long>(type: "bigint", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                principal_kind = table.Column<int>(type: "integer", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_venue_role_assignment", x => x.id);
                table.ForeignKey(
                    name: "fk_venue_role_assignment_venue_venue_id",
                    column: x => x.venue_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "venue",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "group",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                alphabetical_id = table.Column<char>(type: "character(1)", nullable: false),
                display_name = table.Column<string>(type: "text", nullable: true),
                tournament_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_group", x => x.id);
                table.ForeignKey(
                    name: "fk_group_tournament_tournament_id",
                    column: x => x.tournament_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "tournament",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "team",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "text", nullable: false),
                out_of_competition = table.Column<bool>(type: "boolean", nullable: false),
                entry_fee_paid_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                tournament_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_team", x => x.id);
                table.ForeignKey(
                    name: "fk_team_tournament_tournament_id",
                    column: x => x.tournament_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "tournament",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tournament_role_assignment",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                tournament_id = table.Column<long>(type: "bigint", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                principal_kind = table.Column<int>(type: "integer", nullable: false),
                principal_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tournament_role_assignment", x => x.id);
                table.ForeignKey(
                    name: "fk_tournament_role_assignment_tournament_tournament_id",
                    column: x => x.tournament_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "tournament",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "match",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                index = table.Column<int>(type: "integer", nullable: false),
                court = table.Column<short>(type: "smallint", nullable: false),
                kickoff = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                team_selector_a = table.Column<string>(type: "text", nullable: false),
                team_selector_b = table.Column<string>(type: "text", nullable: false),
                finals_round = table.Column<int>(type: "integer", nullable: true),
                playoff_position = table.Column<int>(type: "integer", nullable: true),
                is_currently_playing = table.Column<bool>(type: "boolean", nullable: true),
                score_a = table.Column<int>(type: "integer", nullable: true),
                score_b = table.Column<int>(type: "integer", nullable: true),
                outcome_type = table.Column<int>(type: "integer", nullable: true),
                group_id = table.Column<long>(type: "bigint", nullable: true),
                tournament_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_match", x => x.id);
                table.ForeignKey(
                    name: "fk_match_group_group_id",
                    column: x => x.group_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "group",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_match_tournament_tournament_id",
                    column: x => x.tournament_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "tournament",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "group_participant",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                group_id = table.Column<long>(type: "bigint", nullable: false),
                team_id = table.Column<long>(type: "bigint", nullable: false),
                order = table.Column<int>(type: "integer", nullable: false),
                priority = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_group_participant", x => x.id);
                table.ForeignKey(
                    name: "fk_group_participant_group_group_id",
                    column: x => x.group_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "group",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_group_participant_teams_team_id",
                    column: x => x.team_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "team",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ranking_overwrite",
            schema: "turnierplan_v2",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                placement_rank = table.Column<int>(type: "integer", nullable: false),
                hide_ranking = table.Column<bool>(type: "boolean", nullable: false),
                assign_team_id = table.Column<long>(type: "bigint", nullable: true),
                tournament_id = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ranking_overwrite", x => x.id);
                table.ForeignKey(
                    name: "fk_ranking_overwrite_teams_assign_team_id",
                    column: x => x.assign_team_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "team",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fk_ranking_overwrite_tournament_tournament_id",
                    column: x => x.tournament_id,
                    principalSchema: "turnierplan_v2",
                    principalTable: "tournament",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_api_key_principal_id",
            schema: "turnierplan_v2",
            table: "api_key",
            column: "principal_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_api_key_public_id",
            schema: "turnierplan_v2",
            table: "api_key",
            column: "public_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_api_key_request_api_key_id",
            schema: "turnierplan_v2",
            table: "api_key_request",
            column: "api_key_id");

        migrationBuilder.CreateIndex(
            name: "ix_api_key_role_assignment_api_key_id",
            schema: "turnierplan_v2",
            table: "api_key_role_assignment",
            column: "api_key_id");

        migrationBuilder.CreateIndex(
            name: "ix_api_key_role_assignment_principal_id",
            schema: "turnierplan_v2",
            table: "api_key_role_assignment",
            column: "principal_id");

        migrationBuilder.CreateIndex(
            name: "ix_api_key_role_assignment_principal_kind",
            schema: "turnierplan_v2",
            table: "api_key_role_assignment",
            column: "principal_kind");

        migrationBuilder.CreateIndex(
            name: "ix_group_tournament_id",
            schema: "turnierplan_v2",
            table: "group",
            column: "tournament_id");

        migrationBuilder.CreateIndex(
            name: "ix_group_participant_group_id",
            schema: "turnierplan_v2",
            table: "group_participant",
            column: "group_id");

        migrationBuilder.CreateIndex(
            name: "ix_group_participant_team_id",
            schema: "turnierplan_v2",
            table: "group_participant",
            column: "team_id");

        migrationBuilder.CreateIndex(
            name: "ix_match_group_id",
            schema: "turnierplan_v2",
            table: "match",
            column: "group_id");

        migrationBuilder.CreateIndex(
            name: "ix_match_tournament_id",
            schema: "turnierplan_v2",
            table: "match",
            column: "tournament_id");

        migrationBuilder.CreateIndex(
            name: "ix_organization_public_id",
            schema: "turnierplan_v2",
            table: "organization",
            column: "public_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_organization_role_assignment_organization_id",
            schema: "turnierplan_v2",
            table: "organization_role_assignment",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_organization_role_assignment_principal_id",
            schema: "turnierplan_v2",
            table: "organization_role_assignment",
            column: "principal_id");

        migrationBuilder.CreateIndex(
            name: "ix_organization_role_assignment_principal_kind",
            schema: "turnierplan_v2",
            table: "organization_role_assignment",
            column: "principal_kind");

        migrationBuilder.CreateIndex(
            name: "ix_project_organization_id",
            schema: "turnierplan_v2",
            table: "project",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_project_public_id",
            schema: "turnierplan_v2",
            table: "project",
            column: "public_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_project_role_assignment_principal_id",
            schema: "turnierplan_v2",
            table: "project_role_assignment",
            column: "principal_id");

        migrationBuilder.CreateIndex(
            name: "ix_project_role_assignment_principal_kind",
            schema: "turnierplan_v2",
            table: "project_role_assignment",
            column: "principal_kind");

        migrationBuilder.CreateIndex(
            name: "ix_project_role_assignment_project_id",
            schema: "turnierplan_v2",
            table: "project_role_assignment",
            column: "project_id");

        migrationBuilder.CreateIndex(
            name: "ix_ranking_overwrite_assign_team_id",
            schema: "turnierplan_v2",
            table: "ranking_overwrite",
            column: "assign_team_id");

        migrationBuilder.CreateIndex(
            name: "ix_ranking_overwrite_tournament_id",
            schema: "turnierplan_v2",
            table: "ranking_overwrite",
            column: "tournament_id");

        migrationBuilder.CreateIndex(
            name: "ix_team_tournament_id",
            schema: "turnierplan_v2",
            table: "team",
            column: "tournament_id");

        migrationBuilder.CreateIndex(
            name: "ix_tournament_project_id",
            schema: "turnierplan_v2",
            table: "tournament",
            column: "project_id");

        migrationBuilder.CreateIndex(
            name: "ix_tournament_public_id",
            schema: "turnierplan_v2",
            table: "tournament",
            column: "public_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_tournament_role_assignment_principal_id",
            schema: "turnierplan_v2",
            table: "tournament_role_assignment",
            column: "principal_id");

        migrationBuilder.CreateIndex(
            name: "ix_tournament_role_assignment_principal_kind",
            schema: "turnierplan_v2",
            table: "tournament_role_assignment",
            column: "principal_kind");

        migrationBuilder.CreateIndex(
            name: "ix_tournament_role_assignment_tournament_id",
            schema: "turnierplan_v2",
            table: "tournament_role_assignment",
            column: "tournament_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_normalized_e_mail",
            schema: "turnierplan_v2",
            table: "user",
            column: "normalized_e_mail",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_normalized_user_name",
            schema: "turnierplan_v2",
            table: "user",
            column: "normalized_user_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_principal_id",
            schema: "turnierplan_v2",
            table: "user",
            column: "principal_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_venue_organization_id",
            schema: "turnierplan_v2",
            table: "venue",
            column: "organization_id");

        migrationBuilder.CreateIndex(
            name: "ix_venue_public_id",
            schema: "turnierplan_v2",
            table: "venue",
            column: "public_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_venue_role_assignment_principal_id",
            schema: "turnierplan_v2",
            table: "venue_role_assignment",
            column: "principal_id");

        migrationBuilder.CreateIndex(
            name: "ix_venue_role_assignment_principal_kind",
            schema: "turnierplan_v2",
            table: "venue_role_assignment",
            column: "principal_kind");

        migrationBuilder.CreateIndex(
            name: "ix_venue_role_assignment_venue_id",
            schema: "turnierplan_v2",
            table: "venue_role_assignment",
            column: "venue_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "api_key_request",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "api_key_role_assignment",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "group_participant",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "match",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "organization_role_assignment",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "project_role_assignment",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "ranking_overwrite",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "tournament_role_assignment",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "user",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "venue_role_assignment",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "api_key",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "group",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "team",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "venue",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "tournament",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "project",
            schema: "turnierplan_v2");

        migrationBuilder.DropTable(
            name: "organization",
            schema: "turnierplan_v2");
    }
}
