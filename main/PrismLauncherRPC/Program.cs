using DiscordRPC;
using DiscordRPC.Message;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace PrismLauncherRPC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var client = new DiscordRpcClient("1577003154845859903");

            client.Initialize();

            Console.WriteLine("Prism Launcher RPC started.");

            bool rpcAttivo = false;
            DateTime startTime = DateTime.UtcNow;

            while (true)
            {
                bool prismAperto = Process
                    .GetProcesses()
                    .Any(p => p.ProcessName.Equals(
                        "PrismLauncher",
                        StringComparison.OrdinalIgnoreCase));

                bool minecraftAperto = Process
                    .GetProcesses()
                    .Any(p => p.ProcessName.Equals(
                        "javaw",
                        StringComparison.OrdinalIgnoreCase));

                if (prismAperto)
                {
                    if (!rpcAttivo)
                    {
                        startTime = DateTime.UtcNow;
                        rpcAttivo = true;
                    }

                    client.SetPresence(new RichPresence
                    {
                        Details = "",

                        State = minecraftAperto
                            ? "Playing Minecraft"
                            : "In Launcher",

                        Timestamps = new Timestamps(startTime),

                        Assets = new Assets
                        {
                            LargeImageKey = "prism",
                            LargeImageText = "Prism Launcher"
                        },

                        Buttons = new[]
                        {
                            new Button()
                            {
                                Label = "Play Now!",
                                Url = "https://prismlauncher.org"
                            }
                        }

                    });
                }
                else
                {
                    if (rpcAttivo)
                    {
                        client.ClearPresence();
                        rpcAttivo = false;
                    }
                }
                Thread.Sleep(5000);
            }
        }
    }
}
