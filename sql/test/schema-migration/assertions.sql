select * from turnierplan_temporary.default_project order by id;
select * from turnierplan_temporary.id_mapping order by id;
select * from turnierplan_temporary.user_mapping order by normalized_user_name;
select * from turnierplan_temporary.role_assignment order by id;

select * from turnierplan_v2."__EFMigrationHistory" order by migration_id;
select * from turnierplan_v2."__TPVersionHistory" order by version;
select * from turnierplan_v2.api_key order by id;
select * from turnierplan_v2.api_key_request order by id;
select * from turnierplan_v2.api_key_role_assignment order by id;
select * from turnierplan_v2.organization order by id;
select * from turnierplan_v2.organization_role_assignment order by id;
select id, name, organization_id from turnierplan_v2.project where name like 'Default project (%' order by id;
select * from turnierplan_v2.project where name not like 'Default project (%' order by id;
select * from turnierplan_v2.project_role_assignment order by id;
select * from turnierplan_v2.tournament order by id;
select * from turnierplan_v2.tournament_role_assignment order by id;
select * from turnierplan_v2.user order by id;

select sequencename, last_value from pg_sequences where schemaname = 'turnierplan_v2' order by sequencename;
