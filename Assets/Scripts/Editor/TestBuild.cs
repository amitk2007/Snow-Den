using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Menu <b>Snow-Den › Build For Testing With Friends</b>: a Windows build in <c>Builds/Windows/</c> plus a zip in
/// <c>Builds/</c> to send to friends. For testing only: the zip carries <c>steam_appid.txt</c> (Steam's test app 480),
/// which a Steam release must not ship (guidelines 12 › Steam).
/// </summary>
public static class TestBuild
{
    const string Folder = "Builds/Windows";
    const string Exe = "Snow-Den.exe";

    [MenuItem("Snow-Den/Build For Testing With Friends")]
    public static void BuildForFriends()
    {
        string zip = Build();
        if (zip != null) EditorUtility.RevealInFinder(zip);
    }

    /// <summary>Builds and zips; returns the zip path, or null if the build failed.</summary>
    public static string Build()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(Folder, Exe),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None,
        });
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Test build failed: " + report.summary.result);
            return null;
        }

        File.Copy("steam_appid.txt", Path.Combine(Folder, "steam_appid.txt"), true);
        File.WriteAllText(Path.Combine(Folder, "HOW TO PLAY.txt"), HowToPlay);

        string zip = Path.GetFullPath($"Builds/Snow-Den-test-{Application.version}.zip");
        if (File.Exists(zip)) File.Delete(zip);
        using (var archive = ZipFile.Open(zip, ZipArchiveMode.Create))
        {
            foreach (var file in Directory.GetFiles(Folder, "*", SearchOption.AllDirectories))
            {
                string rel = file.Substring(Folder.Length + 1).Replace('\\', '/');
                if (rel.Contains("_DoNotShip")) continue; // debug symbols, not needed to play
                archive.CreateEntryFromFile(file, "Snow-Den/" + rel, System.IO.Compression.CompressionLevel.Optimal);
            }
        }
        Debug.Log($"Test build ready: {zip} (build {report.summary.guid.ToString().Substring(0, 6)})");
        return zip;
    }

    const string HowToPlay =
@"SNOW-DEN - TEST BUILD (Windows)

1. Unzip the whole folder somewhere (not just the .exe).
2. Start Steam and log in.
3. Double-click Snow-Den.exe. If Windows says ""Windows protected your PC"", press More info, then Run anyway
   (the test build is not signed). Allow it on private networks if Windows Firewall asks.
   Steam shows you as playing ""Spacewar"": that is Steam's test app, used until Snow-Den has its own.

Playing together (up to 4 players):
- The host: Host a crew > Host on Steam (new game, or continue save). Then Esc > Invite friends (Steam) > Invite.
- Friends: start Snow-Den FIRST, then accept the invite in Steam, or use Join a crew > Steam friends > Join.
  (Accepting an invite while Snow-Den is closed tries to start Spacewar instead.)
- Everyone needs the same zip. An older copy gets ""The host has a different version of the game"".

Controls: WASD move, mouse aim, left click use tool, right click snowball, E interact, Q drop,
wheel or 1-9 tools, T pranks, Esc menu.

If something breaks, send the host this file:
%USERPROFILE%\AppData\LocalLow\DefaultCompany\Snow-Den\Player.log
";
}
