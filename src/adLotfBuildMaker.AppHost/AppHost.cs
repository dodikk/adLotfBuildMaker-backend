using Projects;

// TODO: study and apply this article
// https://anthonysimmon.com/dotnet-aspire-non-localhost-endpoints/

var builder = DistributedApplication.CreateBuilder(args);

// === configure database
//

// local docker image, suggested by qwen ai
var postgres = builder
    .AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin(pgAdmin =>
    {
        pgAdmin.WithHostPort(5050);
    });

// template generated, fails with redis
//
// var postgres = 
// builder
//     .AddAzurePostgresFlexibleServer("postgres")
//     .RunAsContainer(postgres =>
//     {
//         postgres.WithDataVolume();
//         postgres.WithPgAdmin(pgAdmin =>
//         {
//             pgAdmin.WithHostPort(5050);
//         });
//     });
    
    
var adLotfBuildMakerDb = postgres.AddDatabase(
      name        : "adLotfBuildMakerDB"
    , databaseName: "adLotfBuildMaker"
);

// === configure redis cache
var redisCacheForWiki = 
builder
    .AddRedis(name: "redis-for-game-wiki")
    .WithDataVolume(isReadOnly: false)
    .WithRedisInsight()
    .WithRedisCommander();
// TODO: maybe add a separate instance for advanced scenario
// builder.AddRedis(name: "redis-for-game-builds");

// === configure auth (keycloak)
//
var keycloakPassword = builder.AddParameter(
      name  : "KeycloakPassword"
    , secret: true
    , value : "admin"
);

int? keycloakPort = builder.ExecutionContext.IsRunMode ? 8080 : null;
var keycloak = 
builder
    .AddKeycloak(
        "keycloak"
        , adminPassword: keycloakPassword
        , port: keycloakPort
    )
    .WithLifetime(ContainerLifetime.Persistent);

var keycloakAuthority = ReferenceExpression.Create(
    $"{keycloak.GetEndpoint("http").Property(EndpointProperty.Url)}/realms/adlotfbuildmaker"
);


// === combine all together
//
var apiProject = 
builder.AddProject<adLotfBuildMaker_Api>("adlotfbuildmaker-api")
        .WithReference(redisCacheForWiki)
        .WaitFor(redisCacheForWiki)
        .WithReference(adLotfBuildMakerDb)
        .WaitFor(adLotfBuildMakerDb)
        .WithEnvironment("Auth__Authority", keycloakAuthority)
        .WithEnvironment("SWAGGERUI_CLIENTID", builder.Configuration["SwaggerUI:ClientId"])
        .WaitFor(keycloak)
        .WithUrls(context =>
        {
            context.Urls.Add(new()
            {
                Url = "/swagger",
                DisplayText = "API Docs",
                Endpoint = context.GetEndpoint("http")
            });
        })
        .WithExternalHttpEndpoints()
        .WithHttpHealthCheck("/health/ready");

builder
    .AddViteApp(
          name: "adlotfbuildmaker-frontend-vue"
        , appDirectory: "../../../adLotfBuildMaker.FrontEnd.vue"
    )
    .WithExternalHttpEndpoints()
    .WithHttpsEndpoint(isProxied: false, port: 3000)
    .WithReference(apiProject)
    .WaitFor(apiProject);

// === post-processing settings
//
if (builder.ExecutionContext.IsRunMode)
{
    keycloak.WithDataVolume()
            .WithRealmImport("./realms");
}


// TODO: uncomment after fixing conflicts of redis and AddAzurePostgresFlexibleServer
// 
// if (builder.ExecutionContext.IsPublishMode)
// {
//     var postgresUser = builder.AddParameter("PostgresUser", value: "postgres");
//     var postgresPassword = builder.AddParameter("PostgresPassword", secret: true);
//     postgres.WithPasswordAuthentication(userName: postgresUser, password: postgresPassword);
//
//     var keycloakDb = postgres.AddDatabase("keycloakDB", "keycloak");
//
//     var keycloakDbUrl = ReferenceExpression.Create(
//         $"jdbc:postgresql://{postgres.Resource.HostName}/{keycloakDb.Resource.DatabaseName}"
//     );
//
//     keycloak.WithEnvironment("KC_HTTP_ENABLED", "true")
//             .WithEnvironment("KC_PROXY_HEADERS", "xforwarded")
//             .WithEnvironment("KC_HOSTNAME_STRICT", "false")
//             .WithEnvironment("KC_DB", "postgres")
//             .WithEnvironment("KC_DB_URL", keycloakDbUrl)
//             .WithEnvironment("KC_DB_USERNAME", postgresUser)
//             .WithEnvironment("KC_DB_PASSWORD", postgresPassword)
//             .WithEndpoint("http", e => e.IsExternal = true);
// }

// === deploy and run
//
// builder.AddAzureContainerAppEnvironment("cae");

builder.Build().Run();