# Aisha

<p align="center">
  <img src="./Aisha.png" alt="Aisha Logo" width="120" height="120">
</p>

<p align="center">
  <b>English</b> | <a href="./README.pt.md">Português</a>
</p>

---

A Discord bot built in **.NET 10**, leveraging **NetCord** and **Google Gemini** for AI chat interactions, currency systems, and user utilities.

---

## ✨ Features

- **🤖 Google Gemini AI Integration**: Chat seamlessly with Aisha using the `/ai` command or by mentioning (`@`) her directly in chat channels. Fully configurable behavior via JSON prompts.
- **🪙 Currency Economy System**: Claim daily currency rewards, transfer currency to other users, and check balances.
- **👤 User Utilities**: Quick inspection of user details, join dates, roles, and high-resolution avatars via Slash or Context Menu commands.
- **📊 Bot Monitoring**: Real-time status checks, uptime tracking, and database statistics.

---

## 🛠️ Tech Stack & Requirements

- **Framework**: [.NET 10 SDK](https://dotnet.microsoft.com/)
- **Discord Library**: [NetCord](https://github.com/NetCordDev/NetCord) (Gateway & Application Commands hosting)
- **Database**: Entity Framework Core with SQLite (`BotDb.db`)
- **AI Provider**: Google GenAI SDK (`Google.GenAI`) powered by Gemini models

---

## ⚙️ Getting Started & Installation

### 1. Prerequisites
- Install [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- Create a Discord Application & Bot in the [Discord Developer Portal](https://discord.com/developers/applications) with **Message Content Intent** enabled.
- Obtain a Google Gemini API key from [Google AI Studio](https://aistudio.google.com/).

### 2. Configuration
1. Clone the repository and navigate to `src/`.
2. Configure your secret keys using .NET User Secrets or environment variables:
   ```bash
   dotnet user-secrets set "Discord:Token" "YOUR_DISCORD_BOT_TOKEN"
   dotnet user-secrets set "Gemini:Key" "YOUR_GEMINI_API_KEY"
   ```
   *Optional*: Set `Database:ConnectionString` to use a specific database path. If not configured, it defaults to a local `BotDb.db` file.
3. Copy `gemini-config.example.json` to `gemini-config.json` and adjust AI parameters (model, temperature, system instructions) as needed.

### 3. Running the Bot
```bash
cd src
dotnet run
```

### Running with Docker
From the repository root, make sure `src/gemini-config.json` exists, then build and run:
```bash
docker build -t aisha:local .
docker run -d --name aisha --restart unless-stopped \
  -e "Discord__Token=YOUR_DISCORD_BOT_TOKEN" \
  -e "Gemini__Key=YOUR_GEMINI_API_KEY" \
  -e "Bot__OwnerId=YOUR_DISCORD_USER_ID" \
  -v aisha-data:/data \
  aisha:local
```
The database is stored in the `aisha-data` volume. Copy an existing `src/BotDb.db` into that volume before the first run if you need to preserve its data. Rebuild the image after changing `gemini-config.json`.

---

## 📜 Commands Reference

### Slash Commands

| Command | Description | Permission |
| :--- | :--- | :--- |
| `/ai` | Explains how Aisha's AI works (or mention `@Aisha` to chat). | Everyone |
| `/bot info` | Displays bot name, ID, creator, and database size. | Everyone |
| `/bot status` | Shows current uptime and operational status. | Everyone |
| `/currency daily` | Claim your daily currency reward (once every 24 hours). | Everyone |
| `/currency send <receiver> <amount>` | Transfer currency to another user via DM notification. | Everyone |
| `/currency check [<user>]` | Check your currency balance or another user's balance. | Everyone |
| `/user info [<user>]` | View detailed user profile information. | Everyone |
| `/user avatar [<user>]` | Get a link to a user's avatar. | Everyone |

### Context Menu (User Commands)

- **`Get user info`**: Right-click any user -> Apps -> `Get user info` to view quick profile info.
- **`Get user avatar`**: Right-click any user -> Apps -> `Get user avatar` to view their avatar.
- **`Send coins to this user`**: Right-click any user -> Apps -> `Send coins to this user` to open a transfer modal.

---

## 📄 License

Distributed under the terms of the [LICENSE](./LICENSE) file.
