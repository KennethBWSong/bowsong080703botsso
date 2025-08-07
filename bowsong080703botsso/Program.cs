using bowsong080703botsso;
using bowsong080703botsso.SSO;
using bowsong080703botsso.Configuration;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Hosting.AspNetCore;
using Microsoft.Agents.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient("WebClient", client => client.Timeout = TimeSpan.FromSeconds(600));
builder.Services.AddHttpContextAccessor();
builder.Services.AddCloudAdapter();
builder.Logging.AddConsole();

// Add AspNet token validation
builder.Services.AddBotAspNetAuthentication(builder.Configuration);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<UserState>();
builder.Services.AddSingleton<ConversationState>();
builder.Services.AddSingleton<SsoDialog>();
builder.Services.AddOptions<BotAuthenticationOptions>().Configure(options =>
{
    options.ClientId = builder.Configuration.GetSection("TeamsFx").GetSection("Authentication").GetSection("ClientId").Value;
    options.ClientSecret = builder.Configuration.GetSection("TeamsFx").GetSection("Authentication").GetSection("ClientSecret").Value;
    options.OAuthAuthority = builder.Configuration.GetSection("TeamsFx").GetSection("Authentication").GetSection("OAuthAuthority").Value;
    options.ApplicationIdUri = builder.Configuration.GetSection("TeamsFx").GetSection("Authentication").GetSection("ApplicationIdUri").Value;
    options.InitiateLoginEndpoint = builder.Configuration.GetSection("TeamsFx").GetSection("Authentication").GetSection("Bot").GetSection("InitiateLoginEndpoint").Value;
});

// Register IStorage.  For development, MemoryStorage is suitable.
// For production Agents, persisted storage should be used so
// that state survives Agent restarts, and operate correctly
// in a cluster of Agent instances.
builder.Services.AddSingleton<IStorage, MemoryStorage>();

// Add AgentApplicationOptions from config.
builder.AddAgentApplicationOptions();


// Add the bot (which is transient)
builder.AddAgent<TeamsSsoBot<SsoDialog>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Map the /api/messages endpoint to the AgentApplication
app.MapPost("/api/messages", async (HttpRequest request, HttpResponse response, IAgentHttpAdapter adapter, IAgent agent, CancellationToken cancellationToken) =>
{
    await adapter.ProcessAsync(request, response, agent, cancellationToken);
});

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Playground")
{
    app.MapGet("/", () => "Command and Response Bot");
    app.MapControllers().AllowAnonymous();
    app.MapRazorPages().AllowAnonymous();
}
else
{
    app.MapControllers();
    app.MapRazorPages();
}

app.Run();