namespace portfolio_v2.Features.Deliveries;

public class DeliveryDTO
{
    public string Date { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "feat";
    public string Context { get; set; } = string.Empty;
    public List<string> Techs { get; set; } = [];
    public List<DeliverySectionDTO> Sections { get; set; } = [];
    public string? Url { get; set; }
}
