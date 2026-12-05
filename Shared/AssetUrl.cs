namespace portfolio_v2.Shared;

public static class AssetUrl
{
    public static string NoCache(string path)
        => $"{path}?v={DateTime.UtcNow.Ticks}";

}