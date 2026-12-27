using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

using BotCore.Database;
using BotCore.Services;
using BotCore.Configuration;

using Google.GenAI;

using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;
using NetCord.Services.ApplicationCommands;

var builder = Host.CreateApplicationBuilder(args);

var discordToken = builder.Configuration["Discord:Token"] ?? throw new InvalidOperationException("Please set up a Discord token.");
var geminiKey = builder.Configuration["Gemini:Key"] ?? throw new InvalidOperationException("Please set up a Gemini key.");

var geminiClient = new Client(apiKey: geminiKey);
var geminiConfig = GeminiConfigLoader.Load(AppContext.BaseDirectory);

var connectionString = builder.Configuration["Database:ConnectionString"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("[Warning] No database connection string configured. Falling back to local default database (BotDb.db).");
    connectionString = "Data Source=BotDb.db";
}

builder.Services.AddDiscordGateway(options =>
{
    options.Token = discordToken;
    options.Intents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent;
})
.AddComponentInteractions<ModalInteraction, ModalInteractionContext>();

builder.Services.AddApplicationCommands(options => {
    options.LocalizationsProvider = new JsonLocalizationsProvider();
});
builder.Services.AddGatewayHandlers(typeof(Program).Assembly);
builder.Services.AddDbContext<BotDatabase>(options => { options.UseSqlite(connectionString); });

builder.Services.AddSingleton(geminiClient);
builder.Services.AddSingleton(geminiConfig);
builder.Services.AddSingleton<GeminiService>();
builder.Services.AddSingleton(sp =>
    new MessageLocalizationService(Path.Combine(AppContext.BaseDirectory, "Localizations")));

builder.Services.AddScoped<CurrencyService>();
builder.Services.AddScoped<UserInfoService>();


var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BotDatabase>();
    await dbContext.Database.MigrateAsync();
}

host.AddModules(typeof(Program).Assembly);

await host.RunAsync();