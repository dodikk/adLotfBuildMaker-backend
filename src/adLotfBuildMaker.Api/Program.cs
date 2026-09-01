using Azure.Identity;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Shared.Cors;
using adLotfBuildMaker.Api.Shared.ErrorHandling;
using adLotfBuildMaker.Api.Shared.OpenApi;
using adLotfBuildMaker.Api.Shared.Authentication;
using Microsoft.AspNetCore.HttpLogging;
using adLotfBuildMaker.Api.Features.Runes;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails()
                .AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddRequestTimeouts(
    options =>
    {
        options.AddPolicy("api-read", TimeSpan.FromSeconds(3));
        options.AddPolicy("api-write", TimeSpan.FromSeconds(5));
        // options.AddPolicy("api-blob", TimeSpan.FromSeconds(120));
    }
);

var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ManagedIdentityClientId = builder.Configuration["AZURE_CLIENT_ID"]
});

builder.AddRedisClient(connectionName: "redis-for-game-wiki");
builder.Services.AddHybridCache(hybridCacheOptions =>
{
    hybridCacheOptions.DefaultEntryOptions = 
        new HybridCacheEntryOptions
        {
            // TODO: [cache] tune these values for app use-case
            // 
            Expiration           = TimeSpan.FromMinutes(60),
            LocalCacheExpiration = TimeSpan.FromMinutes(10),
        };
});

builder.AddadLotfBuildMakerNpgsql<adLotfBuildMakerContext>("adLotfBuildMakerDB", credential);

// Configure authentication options with validation
builder.Services
    .AddOptions<AuthOptions>()
    .Bind(builder.Configuration.GetSection(AuthOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Register the JWT Bearer options configurator first
builder.Services.ConfigureOptions<JwtBearerOptionsSetup>();

// Then add the authentication services
builder.Services
    .AddAuthentication()
    .AddJwtBearer(bearerOptions =>
    {
        bearerOptions.TokenValidationParameters = new TokenValidationParameters
        {
            //
            // TODO: rewrite properly with appsettings.json 
            // temporary workaround for http401 errors from vue front-end
            // 
            ValidAudiences = [
                  "account"
                , "adlotfbuildmaker-api"
                , "adlotfbuildmaker-vue-app"
            ]
        };
    });

builder.Services.AddAuthorizationBuilder();

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.RequestMethod |
                            HttpLoggingFields.RequestPath |
                            HttpLoggingFields.ResponseStatusCode |
                            HttpLoggingFields.Duration;
    options.CombineLogs = true;
});

builder.AddadLotfBuildMakerOpenApi();

builder.AddadLotfBuildMakerCors();

builder.Services.AddValidation();

var app = builder.Build();

app.UseCors();

app.MapDefaultEndpoints();
app.MapRunesApi();
// app.MapCategories();

app.UseHttpLogging();

if (app.Environment.IsDevelopment())
{
    app.UseadLotfBuildMakerSwaggerUI();
}
else
{
    app.UseExceptionHandler();
}

app.UseStatusCodePages();
app.UseRequestTimeouts();

await app.MigrateDbAsync();

app.Run();