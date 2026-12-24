using System.Text.Json.Serialization;

namespace EquiLedger.API.DTOs.AlphaVantage;

public sealed class AlphaVantageQuoteResponse
{
    [JsonPropertyName("Global Quote")]
    public PublicDataDTO? GlobalQuote { get; set; }

    [JsonPropertyName("Information")]
    public string? Information { get; set; }

    [JsonPropertyName("Note")]
    public string? Note { get; set; }

    [JsonPropertyName("Error Message")]
    public string? ErrorMessage { get; set; }
}