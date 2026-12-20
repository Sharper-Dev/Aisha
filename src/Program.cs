using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

using PurpleKirbyBot.Database;
using PurpleKirbyBot.Services;
using PurpleKirbyBot.Configuration;

using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;

using Google.GenAI;
using Google.GenAI.Types;

var builder = Host.CreateApplicationBuilder(args);

var token = builder.Configuration["Discord:Token"] ?? throw new InvalidOperationException("Please set up a Discord token.");
var geminiKey = builder.Configuration["Gemini:Key"] ?? throw new InvalidOperationException("Please set up a Gemini key.");

var geminiClient = new Client(apiKey: geminiKey);
var geminiConfig = GeminiConfigLoader.Load(AppContext.BaseDirectory);

var connectionString = "Data Source=PurpleKirbyBot.db";

builder.Services.AddDiscordGateway(options =>
{
    options.Token = token;
    options.Intents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent;
});

builder.Services.AddApplicationCommands();
builder.Services.AddGatewayHandlers(typeof(Program).Assembly);
builder.Services.AddDbContext<BotDatabase>(options =>
{
    options.UseSqlite(connectionString);
});
builder.Services.AddSingleton(geminiClient);
builder.Services.AddSingleton(geminiConfig);
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddScoped<UserInfoService>();
builder.Services.AddSingleton<GeminiService>();

var host = builder.Build();
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BotDatabase>();
    dbContext.Database.EnsureCreated();
}
host.AddModules(typeof(Program).Assembly);

await host.RunAsync();