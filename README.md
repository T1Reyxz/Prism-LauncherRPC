# PrismLauncherRPC

Shows your Prism Launcher activity on Discord with:

- ✅ Prism Launcher Icon
- ✅ Launcher status detection
- ✅ Minecraft detection
- ✅ Elapsed play time
- ✅ Automatic RPC updates
- ✅ Works with Discord, Discord PTB and Discord Canary

## Features

- Detects when Prism Launcher is opened
- Detects when Minecraft is running
- Automatically updates Discord Rich Presence
- Automatically clears presence when Prism Launcher closes
- Lightweight and easy to use

## Requirements

- Windows
- .NET
- Discord Desktop
- Prism Launcher

## Setup
⚠️ Before you do this, you need to create an Application here: [Discord Developer Portal](https://discord.com/developers/applications/) ⚠️

1. Clone the repository:

```bash
git clone https://github.com/YourUsername/PrismLauncherRPC.git
```

2. Open the project in Visual Studio Community.

3. Restore NuGet packages and Install "Discord Rich Presence" by lachee.

4. Build the project.

5. Run:

```text
PrismLauncherRPC.exe
```

## Discord Application

This project uses a custom Discord Application.

Replace the Client ID in `Program.cs` if you want to use your own application:

```csharp
var client = new DiscordRpcClient("YOUR_CLIENT_ID");
```

## Credits

- Reyxz
- Lachee

## Disclaimer

This project is not affiliated with Prism Launcher or Discord.

The author assumes no responsibility for any damages, issues, or consequences resulting from the use of this software. Use at your own risk.

A custom Discord Rich Presence for Prism Launcher.

## Copyright

Copyright (C) 2026 Reyxz All rights reserved.


