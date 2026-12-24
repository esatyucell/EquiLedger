namespace EquiLedger.API.Options;

public sealed class optionsAPI
{
    public const string SectionName = "AlphaVantage";

    public string BaseUrl { get; set; } = "https://www.alphavantage.co/";
    public string ApiKey { get; set; } = string.Empty;
}