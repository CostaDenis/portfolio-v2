using System.Text.Json.Serialization;

namespace portfolio_v2.Shared.Layout;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ESideMenuPosition
{
    Top,
    Bottom
}
