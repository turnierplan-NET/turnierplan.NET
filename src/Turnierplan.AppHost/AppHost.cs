var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("turnierplan-postgres")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .AddDatabase("turnierplan-database");

var server = builder.AddDotnetProject("turnierplan-server", "../Turnierplan.Server/Turnierplan.Server.csproj")
    .WaitFor(database)
    .WithHttpHealthCheck("/health")
    .WithEnvironment("Database__ConnectionString", database.Resource.ConnectionStringExpression);

builder.AddExternalService("turnierplan-api-docs","http://localhost:3350/scalar")
    .WithHttpHealthCheck("/scalar")
    .WithParentRelationship(server);

if (builder.Configuration.GetValue("TURNIERPLAN_ASPIRE_RUN_CLIENT", defaultValue: false))
{
    builder.AddJavaScriptApp("turnierplan-client", "../Turnierplan.App/Client")
        .WithRunScript("start")
        .WithHttpEndpoint(45001, isProxied: false)
        .WithHttpHealthCheck("/index.html")
        .WithNpm(install: true, installCommand: "ci");
}
else
{
    // When starting locally without client app, add an external resource with the client app URL
    // and health check so that the client app is still visible and accessible in the dashboard.
    builder.AddExternalService("turnierplan-client", "http://localhost:45001")
        .WithHttpHealthCheck("/index.html");
}

builder.Build().Run();
