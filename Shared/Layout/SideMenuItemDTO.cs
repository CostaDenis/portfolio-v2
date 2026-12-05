namespace portfolio_v2.Shared.Layout;

public class SideMenuItemDTO
{
    public string Route { get; set; } = string.Empty;
    public string ImageSrc { get; set; } = string.Empty;
    public string HoverImageSrc { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ESideMenuPosition Position { get; set; } = ESideMenuPosition.Top;
}
