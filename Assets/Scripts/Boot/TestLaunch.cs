using System;

/// <summary>
/// Command-line switches for testing two players on one PC (see tools/TwoPlayerTest.ps1):
/// -snowden-host (start a crew on the local network), -snowden-join &lt;address&gt; (join one, retrying until the host
/// is up), -snowden-name &lt;name&gt; (player name), -snowden-nosave (never write the save file).
/// </summary>
public static class TestLaunch
{
    public static bool Host { get; private set; }
    public static string JoinAddress { get; private set; }
    public static string Name { get; private set; }
    public static bool NoSave { get; private set; }

    /// <summary>True until the menu has acted on -snowden-host or -snowden-join once.</summary>
    public static bool Pending { get; set; }

    static TestLaunch()
    {
        var args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            string next = i + 1 < args.Length ? args[i + 1] : null;
            switch (args[i])
            {
                case "-snowden-host": Host = true; break;
                case "-snowden-join": JoinAddress = next; break;
                case "-snowden-name": Name = next; break;
                case "-snowden-nosave": NoSave = true; break;
            }
        }
        Pending = Host || !string.IsNullOrEmpty(JoinAddress);
    }

    /// <summary>The name to show for this player: the test name, the Steam name, or a fallback.</summary>
    public static string PlayerName(string fallback) =>
        !string.IsNullOrEmpty(Name) ? Name : SteamService.Ready ? SteamService.PlayerName : fallback;
}
