# Aisha

<p align="center">
  <img src="./Aisha.png" alt="Aisha Logo" width="120" height="120">
</p>

<p align="center">
  <b>English</b> | <a href="./README.pt.md">Português</a>
</p>

---

A Discord bot built in **.NET 10**, leveraging **NetCord** and **Google Gemini** for AI chat interactions, currency systems, and user utilities.

## ⚠️ Project Status: Alpha Version

This project is in **active development**. Features may change, and APIs or configurations are subject to updates.

---

## ✨ Features

- **🤖 Google Gemini AI Integration**: Chat seamlessly with Aisha using the `/ai` command or by mentioning (`@`) her directly in chat channels. Fully configurable behavior via JSON prompts.
- **🪙 Currency Economy System**: Claim daily currency rewards, transfer currency to other users, and manage balances with administrative tools.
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
3. Copy `gemini-config.example.json` to `gemini-config.json` and adjust AI parameters (model, temperature, system instructions) as needed.

### 3. Running the Bot
```bash
cd src
dotnet run
```

---

## 📜 Commands Reference

### Slash Commands

| Command | Description | Permission |
| :--- | :--- | :--- |
| `/ai` | Explains how Aisha's AI works (or mention `@Aisha` to chat). | Everyone |
| `/bot info` | Displays bot name, ID, creator, and database size. | Everyone |
| `/bot status` | Shows current uptime and operational status. | Everyone |
| `/currency daily` | Claim your daily currency reward (once every 24 hours). | Everyone |
| `/currency send <user> <amount>` | Transfer currency to another user via DM notification. | Everyone |
| `/currency get [<user>]` | Check your currency balance or another user's balance. | Everyone |
| `/currency set <user> <amount>` | Set a user's exact currency balance. | Owner Only |
| `/currency add <user> <amount>` | Add currency to a user's balance. | Owner Only |
| `/currency remove <user> <amount>` | Remove currency from a user's balance. | Owner Only |
| `/user info [<user>]` | View detailed user profile information. | Everyone |
| `/user avatar [<user>]` | Get a link to a user's avatar. | Everyone |

### Context Menu (User Commands)

- **`Get information about a user.`**: Right-click any user -> Apps -> `Get information about a user.` to view quick profile info.
- **`Get the avatar of a user.`**: Right-click any user -> Apps -> `Get the avatar of a user.` to view their avatar.

---

## 📄 License

Distributed under the terms of the [LICENSE](./LICENSE) file.
