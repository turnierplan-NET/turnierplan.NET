-- noinspection SqlWithoutWhereForFile
-- 
--  __                                                     ___                                        __
-- /\ \__                        __                       /\_ \                                      /\ \__
-- \ \ ,_\  __  __  _ __    ___ /\_\     __   _ __   _____\//\ \      __      ___         ___      __\ \ ,_\
--  \ \ \/ /\ \/\ \/\`'__\/' _ `\/\ \  /'__`\/\`'__\/\ '__`\\ \ \   /'__`\  /' _ `\     /' _ `\  /'__`\ \ \/
--   \ \ \_\ \ \_\ \ \ \/ /\ \/\ \ \ \/\  __/\ \ \/ \ \ \L\ \\_\ \_/\ \L\.\_/\ \/\ \  __/\ \/\ \/\  __/\ \ \_
--    \ \__\\ \____/\ \_\ \ \_\ \_\ \_\ \____\\ \_\  \ \ ,__//\____\ \__/.\_\ \_\ \_\/\_\ \_\ \_\ \____\\ \__\
--     \/__/ \/___/  \/_/  \/_/\/_/\/_/\/____/ \/_/   \ \ \/ \/____/\/__/\/_/\/_/\/_/\/_/\/_/\/_/\/____/ \/__/
--                                                     \ \_\
--                                                      \/_/   database migration script V1 -> V2
--
-- This SQL script will migrate existing data from a turnierplan.NET <= 2026.3 database to the new database
-- schema required by versions 2027.1 and later. This script will migrate ALL data from the old schema to the
-- new schema except for the following:
--
--  * API keys and existing API key request logs are not migrated due to a change of API key ownership.
--
-- Run this script if and only if all the following conditions are met!
--
--  1) You are running PostgreSQL 17 or later. This is required for the random() function used to generate pseudo-random
--     identifiers based on 8-byte integers (bigint).
--
--  2) All migrations up to turnierplan.NET 2026.3.0 have been applied. This can be verified using the following command:
--         select "MigrationId" from turnierplan."__EFMigrationHistory" order by "MigrationId" desc limit 1;
--     It should return '20260307185525_Add_UserAllowCreateOrganization'. If not, install and run turnierplan.NET 2026.3.0
--     once to apply the missing migrations.
--
--  3) The 'turnierplan_v2' schema does not exist yet. In other words, you must not run turnierplan.NET 2027.1 or newer
--     before executing this migration script. This script will drop the 'turnierplan_v2' if it already exists.
--
-- Note that this script does not delete or change any existing data in the v1 schema. Also, this script is designed
-- to run idempotently such that running the migration multiple times will always result in the exact same result.
--
--
--                  **** ALWAYS CREATE A BACKUP OF THE DATABASE BEFORE RUNNING THIS SCRIPT! ****
--
--
-- This script is licensed under AGPL-3.0
-- (C) 2026 Elias Hörner
--

/* 
[-]  __EFMigrationHistory
[X]  __TPVersionHistory
[-]  ApiKeyRequests
[-]  ApiKeys
[ ]  ApplicationChangeLogs
[ ]  Applications
[ ]  ApplicationTeamLabel
[ ]  ApplicationTeams
[ ]  Documents
[X]  Folders
[X]  GroupParticipants
[X]  Groups
[X]  IAM_ApiKey
[X]  IAM_Folder
[X]  IAM_Image
[X]  IAM_Organization
[X]  IAM_PlanningRealm
[X]  IAM_Tournament
[X]  IAM_Venue
[ ]  Images
[ ]  InvitationLinkEntries
[ ]  InvitationLinks
[ ]  Labels
[X]  Matches
[X]  Organizations
[ ]  PlanningRealms
[X]  RankingOverwrites
[ ]  TeamLinks
[X]  Teams
[ ]  TournamentClasses
[ ]  Tournaments
[X]  Users
[X]  Venues

[ ] Wrap in transaction
[ ] Ensure the numeric role ids are consistent
[ ] Integrate DDL for schema and update test bash script accordingly
[ ] Add all tables to assertions.sql in tests
[ ] Add migration for API keys

*/

-- Create the version history table first. Also, don't use 'if not exists' because we want
-- to ensure that turnierplan.NET was never started until now with a new version.

create table turnierplan_v2."__TPVersionHistory"
(
    version   text                     not null unique,
    major     integer                  not null,
    minor     integer                  not null,
    patch     integer                  not null,
    timestamp timestamp with time zone not null
);

-- Create a temporary schema which contains some temporary tables required during the migration.
-- This step will explicitly fail if the schema already exists from a previous (failed) migration run.

create schema turnierplan_temporary;

-- Define a function to create a pseudo-random public ID

create function turnierplan_temporary.random_public_id() returns bigint
    language plpgsql as
$$
declare
    result bigint;
begin
    select * into result from random(-9223372036854775808, 9223372036854775807);
    return result;
end;
$$;

-- Copy entries from the version history table

insert into turnierplan_v2."__TPVersionHistory" (version, major, minor, patch, timestamp)
select "Version", "Major", "Minor", "Patch", "Timestamp"
from turnierplan."__TPVersionHistory";

-- Schema v1 uses a guid as the primary key while schema v2 uses a numeric id. However, this is no problem
-- below because role assignments are based on the principal ID which stays a guid.

insert into turnierplan_v2.user (principal_id, created_at, user_name, normalized_user_name, full_name, e_mail,
                                 normalized_e_mail, password_hash, is_administrator, allow_create_organization,
                                 last_password_change, last_login, security_stamp)
select "PrincipalId",
       "CreatedAt",
       "UserName",
       "NormalizedUserName",
       "FullName",
       "EMail",
       "NormalizedEMail",
       "PasswordHash",
       "IsAdministrator",
       "AllowCreateOrganization",
       "LastPasswordChange",
       "LastLogin",
       "SecurityStamp"
from turnierplan."Users";

-- Dump all role assignments from the schema v1 into a single temporary table. This reduces the number of duplicated
-- commands required for the mapping of the API key and user principal IDs. The old schema stores the principal as a
-- formatted string whereas the new schema uses separate columns for the numeric principal kind and the principal uuid.

create table turnierplan_temporary.role_assignment
(
    id               serial primary key,
    source_table     text        not null,
    source_principal text        not null,
    entity_id        bigint      not null,
    created_at       timestamptz not null,
    role             integer     not null,
    principal_kind   text        not null,
    principal_kind_n integer     not null,
    principal_id     uuid        not null
);

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_ApiKey',
       "Principal",
       "ApiKeyId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_ApiKey";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_Folder',
       "Principal",
       "FolderId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_Folder";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_Image',
       "Principal",
       "ImageId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_Image";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_Organization',
       "Principal",
       "OrganizationId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_Organization";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_PlanningRealm',
       "Principal",
       "PlanningRealmId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_PlanningRealm";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_Tournament',
       "Principal",
       "TournamentId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_Tournament";

insert into turnierplan_temporary.role_assignment (source_table, source_principal, entity_id, created_at, role,
                                                   principal_kind, principal_kind_n, principal_id)
select 'IAM_Venue',
       "Principal",
       "VenueId",
       "CreatedAt",
       "Role",
       split_part("Principal", ':', 1),
       0,
       split_part("Principal", ':', 2) ::uuid
from turnierplan."IAM_Venue";

update turnierplan_temporary.role_assignment
set principal_kind_n = 1
where role_assignment.principal_kind = 'ApiKey';
update turnierplan_temporary.role_assignment
set principal_kind_n = 2
where role_assignment.principal_kind = 'User';

-- Create a temporary table which contains the mappings from the old primary keys to the new primary keys. This is
-- necessary, because all entities are inserted into the schema v2 tables without directly copying the IDs.

create table turnierplan_temporary.id_mapping
(
    id          serial not null,
    entity_type text   not null,
    old_id      bigint not null,
    new_id      bigint not null
);

-- Create a function for easy access of the id mapping table data

create function turnierplan_temporary.get_mapped_entity_id(entity_type text, old_id bigint) returns bigint
    language plpgsql as
$$
declare
    result bigint;
begin
    select id_mapping.new_id
    into result
    from turnierplan_temporary.id_mapping
    where id_mapping.entity_type = $1
      and id_mapping.old_id = $2;
    return result;
end;
$$;

-- Migrate organizations, create ID mappings and migrate role assignments

insert into turnierplan_v2.organization (public_id, created_at, name)
select "PublicId", "CreatedAt", "Name"
from turnierplan."Organizations";

insert into turnierplan_temporary.id_mapping (entity_type, old_id, new_id)
select 'organization',
       "Organizations"."Id",
       organization.id
from turnierplan_v2.organization
         inner join turnierplan."Organizations" on organization.public_id = "Organizations"."PublicId";

insert into turnierplan_v2.organization_role_assignment (created_at, organization_id, role, principal_kind, principal_id)
select created_at,
       turnierplan_temporary.get_mapped_entity_id('organization', turnierplan_temporary.role_assignment.entity_id),
       role,
       principal_kind_n,
       principal_id
from turnierplan_temporary.role_assignment
where source_table = 'IAM_Organization';

-- Migrate venues, create ID mappings and migrate role assignments

insert into turnierplan_v2.venue (organization_id, public_id, created_at, name, description, address_details,
                                  external_links)
select turnierplan_temporary.get_mapped_entity_id('organization', "OrganizationId"),
       "PublicId",
       "CreatedAt",
       "Name",
       "Description",
       "AddressDetails",
       "ExternalLinks"
from turnierplan."Venues";

insert into turnierplan_temporary.id_mapping (entity_type, old_id, new_id)
select 'venue',
       "Venues"."Id",
       venue.id
from turnierplan_v2.venue
         inner join turnierplan."Venues" on venue.public_id = "Venues"."PublicId";

insert into turnierplan_v2.venue_role_assignment (created_at, venue_id, role, principal_kind, principal_id)
select created_at,
       turnierplan_temporary.get_mapped_entity_id('venue', turnierplan_temporary.role_assignment.entity_id),
       role,
       principal_kind_n,
       principal_id
from turnierplan_temporary.role_assignment
where source_table = 'IAM_Venue';

-- Create a "default" project inside each organization

insert into turnierplan_v2.project (public_id, created_at, name, organization_id)
select turnierplan_temporary.random_public_id(),
       NOW(),
       ('Default project (' || organization.name || ')'),
       organization.id
from turnierplan_v2.organization;

create table turnierplan_temporary.default_project
(
    id                 serial primary key,
    organization_id    bigint not null,
    default_project_id bigint not null
);

insert into turnierplan_temporary.default_project (organization_id, default_project_id)
select project.organization_id, project.id
from turnierplan_v2.project;

-- Migrate existing folders (incl. role assignments) as projects

insert into turnierplan_v2.project (public_id, created_at, name, organization_id)
select "PublicId", "CreatedAt", "Name", "OrganizationId"
from turnierplan."Folders";

insert into turnierplan_temporary.id_mapping (entity_type, old_id, new_id)
select 'folder_project',
       "Folders"."Id",
       project.id
from turnierplan_v2.project
         inner join turnierplan."Folders" on project.public_id = "Folders"."PublicId"
where (select count(*) from turnierplan_temporary.default_project where default_project_id = project.id) = 0;

insert into turnierplan_v2.project_role_assignment (created_at, project_id, role, principal_kind, principal_id)
select created_at,
       turnierplan_temporary.get_mapped_entity_id('folder_project', turnierplan_temporary.role_assignment.entity_id),
       role,
       principal_kind_n,
       principal_id
from turnierplan_temporary.role_assignment
where source_table = 'IAM_Folder';

-- Migrate existing tournaments w/o a folder into the corresponding organization's default project

insert into turnierplan_v2.tournament (public_id, created_at, name, visibility, project_id)
select "Tournaments"."PublicId",
       "Tournaments"."CreatedAt",
       "Tournaments"."Name",
       "Tournaments"."Visibility",
       (select default_project.default_project_id id
        from turnierplan_temporary.default_project
        where default_project.organization_id =
              turnierplan_temporary.get_mapped_entity_id('organization', "Tournaments"."OrganizationId"))
from turnierplan."Tournaments"
where "FolderId" is null;

-- Migrate existing tournaments with a folder into the corresponding project

insert into turnierplan_v2.tournament (public_id, created_at, name, visibility, project_id)
select "Tournaments"."PublicId",
       "Tournaments"."CreatedAt",
       "Tournaments"."Name",
       "Tournaments"."Visibility",
       project.id
from turnierplan."Tournaments"
         inner join turnierplan."Folders" on "Tournaments"."FolderId" = "Folders"."Id"
         inner join turnierplan_v2.project on project.public_id = "Folders"."PublicId";

-- Create ID mappings for the tournaments

insert into turnierplan_temporary.id_mapping (entity_type, old_id, new_id)
select 'tournament',
       "Tournaments"."Id",
       tournament.id
from turnierplan_v2.tournament
         inner join turnierplan."Tournaments" on tournament.public_id = "Tournaments"."PublicId";

-- Migrate role assignments of existing tournaments

insert into turnierplan_v2.tournament_role_assignment (created_at, tournament_id, role, principal_kind, principal_id)
select created_at,
       turnierplan_temporary.get_mapped_entity_id('tournament', turnierplan_temporary.role_assignment.entity_id),
       role,
       principal_kind_n,
       principal_id
from turnierplan_temporary.role_assignment
where source_table = 'IAM_Tournament';

-- In the old schema, each team, group and match has an id which is unique only in the context of its tournament.
-- In the new schema, each team has a globally unique numeric id. Because of this, we must add a temporary column
-- to hold the legacy id until the end of the migration.

alter table turnierplan_v2.team
    add column legacy_id int;
alter table turnierplan_v2.group
    add column legacy_id int;

-- Migrate all teams, groups, group participants and ranking overwrites

insert into turnierplan_v2.team (name, out_of_competition, entry_fee_paid_at, tournament_id, legacy_id)
select "Teams"."Name",
       "Teams"."OutOfCompetition",
       "Teams"."EntryFeePaidAt",
       turnierplan_temporary.get_mapped_entity_id('tournament', "Teams"."TournamentId"),
       "Teams"."Id"
from turnierplan."Teams";

insert into turnierplan_v2.group (alphabetical_id, display_name, tournament_id, legacy_id)
select "Groups"."AlphabeticalId",
       "Groups"."DisplayName",
       turnierplan_temporary.get_mapped_entity_id('tournament', "Groups"."TournamentId"),
       "Groups"."Id"
from turnierplan."Groups";

insert into turnierplan_v2.group_participant (group_id, team_id, order_index, priority)
select (select id
        from turnierplan_v2.group
        where
            tournament_id = turnierplan_temporary.get_mapped_entity_id('tournament', "GroupParticipants"."TournamentId")
          and legacy_id = "GroupParticipants"."GroupId"),
       (select id
        from turnierplan_v2.team
        where
            tournament_id = turnierplan_temporary.get_mapped_entity_id('tournament', "GroupParticipants"."TournamentId")
          and legacy_id = "GroupParticipants"."TeamId"),
       "GroupParticipants"."Order",
       "GroupParticipants"."Priority"
from turnierplan."GroupParticipants";

insert into turnierplan_v2.ranking_overwrite (placement_rank, hide_ranking, assign_team_id, tournament_id)
select "RankingOverwrites"."PlacementRank",
       "RankingOverwrites"."HideRanking",
       (select id
        from turnierplan_v2.team
        where
            tournament_id = turnierplan_temporary.get_mapped_entity_id('tournament', "RankingOverwrites"."TournamentId")
          and legacy_id = "RankingOverwrites"."AssignTeamId"),
       turnierplan_temporary.get_mapped_entity_id('tournament', "RankingOverwrites"."TournamentId")
from turnierplan."RankingOverwrites";

-- Migrate all matches - they need some special care for converting the team selectors

insert into turnierplan_v2.match (index, court, kickoff, team_selector_a, team_selector_b, finals_round,
                                  playoff_position, is_currently_playing, score_a, score_b, outcome_type, group_id,
                                  tournament_id)
select "Matches"."Index",
       "Matches"."Court",
       "Matches"."Kickoff",
       "Matches"."TeamSelectorA",
       "Matches"."TeamSelectorB",
       "Matches"."FinalsRound",
       "Matches"."PlayoffPosition",
       "Matches"."IsCurrentlyPlaying",
       "Matches"."ScoreA",
       "Matches"."ScoreB",
       "Matches"."OutcomeType",
       (select id
        from turnierplan_v2.group
        where tournament_id = turnierplan_temporary.get_mapped_entity_id('tournament', "Matches"."TournamentId")
          and legacy_id = "Matches"."GroupId"),
       turnierplan_temporary.get_mapped_entity_id('tournament', "Matches"."TournamentId")
from turnierplan."Matches";

-- Team selectors 'G' reference a group by id

update turnierplan_v2.match
set team_selector_a = concat('G',
                             (select id
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_a, '^G(\d+)/(\d+)$'))[1]::int),
                             '/',
                             (regexp_match(team_selector_a, '^G(\d+)/(\d+)$'))[2])
where team_selector_a like 'G%';

update turnierplan_v2.match
set team_selector_b = concat('G',
                             (select id
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_b, '^G(\d+)/(\d+)$'))[1]::int),
                             '/',
                             (regexp_match(team_selector_b, '^G(\d+)/(\d+)$'))[2])
where team_selector_b like 'G%';

-- Team selectors 'N' reference one or multiple groups by id

update turnierplan_v2.match
set team_selector_a = concat('N',
                             (select string_agg(id::text, ',')
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = any
                                    (string_to_array(
                                            (regexp_match(team_selector_a, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[1],
                                            ',')::int[])),
                             '/',
                             (regexp_match(team_selector_a, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[2],
                             '/',
                             (regexp_match(team_selector_a, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[3])
where team_selector_a like 'N%';

update turnierplan_v2.match
set team_selector_b = concat('N',
                             (select string_agg(id::text, ',')
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = any (string_to_array(
                                      (regexp_match(team_selector_b, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[1],
                                      ',')::int[])),
                             '/',
                             (regexp_match(team_selector_b, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[2],
                             '/',
                             (regexp_match(team_selector_b, '^N(\d+(?:,\d+)*)/(\d+)/(\d+)$'))[3])
where team_selector_b like 'N%';

-- Team selectors 'R' reference a group by id

update turnierplan_v2.match
set team_selector_a = concat('R',
                             (select id
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_a, '^R(\d+)/(\d+)$'))[1]::int),
                             '/',
                             (regexp_match(team_selector_a, '^R(\d+)/(\d+)$'))[2])
where team_selector_a like 'R%';

update turnierplan_v2.match
set team_selector_b = concat('R',
                             (select id
                              from turnierplan_v2.group
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_b, '^R(\d+)/(\d+)$'))[1]::int),
                             '/',
                             (regexp_match(team_selector_b, '^R(\d+)/(\d+)$'))[2])
where team_selector_b like 'R%';

-- Team selectors 'W/L' reference a match by index in schema v1 - but new schema references match by id

update turnierplan_v2.match
set team_selector_a = concat((regexp_match(team_selector_a, '^([WL])'))[1],
                             (select id
                              from turnierplan_v2.match as target_match
                              where target_match.tournament_id = match.tournament_id
                                and target_match.index = (regexp_match(match.team_selector_a, '^[WL](\d+)$'))[1]::int))
where team_selector_a like 'W%'
   or team_selector_a like 'L%';

update turnierplan_v2.match
set team_selector_b = concat((regexp_match(team_selector_b, '^([WL])'))[1],
                             (select id
                              from turnierplan_v2.match as target_match
                              where target_match.tournament_id = match.tournament_id
                                and target_match.index = (regexp_match(match.team_selector_b, '^[WL](\d+)$'))[1]::int))
where team_selector_b like 'W%'
   or team_selector_b like 'L%';

-- Team selectors 'T' reference a team by id

update turnierplan_v2.match
set team_selector_a = concat('T',
                             (select id
                              from turnierplan_v2.team
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_a, '^G(\d+)$'))[1]::int))
where team_selector_a like 'T%';

update turnierplan_v2.match
set team_selector_b = concat('T',
                             (select id
                              from turnierplan_v2.team
                              where tournament_id = match.tournament_id
                                and legacy_id = (regexp_match(team_selector_b, '^G(\d+)$'))[1]::int))
where team_selector_b like 'T%';

-- Drop the legacy_id columns since they are no longer needed

alter table turnierplan_v2.team
    drop column legacy_id;
alter table turnierplan_v2.group
    drop column legacy_id;
