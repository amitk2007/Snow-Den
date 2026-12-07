/// <summary>Scene names, as listed in the build profile.</summary>
public static class SceneNames
{
    public const string Boot = "Boot";
    public const string MainMenu = "MainMenu";
    public const string Game = "Game";
}

/// <summary>Messages shown as toasts; the event carries the id and one value.</summary>
public enum ToastId
{
    PlayerJoined,
    PlayerLeft,
    NeedVan,
    HandsFull,
    CarryFull,
    NotEnough,
    GateLocked,
    Saved,
}
