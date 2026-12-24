using System.Globalization;
using System.Net.Http.Json;
using EquiLedger.API.DTOs.AlphaVantage;
using EquiLedger.API.Options;
using Microsoft.Extensions.Options;

namespace EquiLedger.API.MarketData.AlphaVantageConcrete;

public class AlphaVantageClient : IMarketDataProvider
{
    private readonly HttpClient _httpClient;
    private readonly optionsAPI _options;

    public AlphaVantageClient(HttpClient httpClient, IOptions<optionsAPI> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<StockQuote?> GetQuoteAsync(string symbol, CancellationToken ct = default)
    {
        // 1. Adresi kur
        var baseUrl = _options.BaseUrl.Trim('/');
        var url = $"{baseUrl}/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_options.ApiKey}";

        // 2. İsteği at, gelen JSON'u ham DTO'ya çevir
        var response = await _httpClient.GetFromJsonAsync<AlphaVantageQuoteResponse>(url, ct);
        var dto = response?.GlobalQuote;

        if (dto is null || string.IsNullOrWhiteSpace(dto.Symbol))
            return null;

        // 3. Kendi temiz modelimize (StockQuote) çevir ve döndür
        return new StockQuote(
            Symbol: dto.Symbol,
            Open: decimal.Parse(dto.Open!, CultureInfo.InvariantCulture),
            High: decimal.Parse(dto.High!, CultureInfo.InvariantCulture),
            Low: decimal.Parse(dto.Low!, CultureInfo.InvariantCulture),
            Price: decimal.Parse(dto.Price!, CultureInfo.InvariantCulture),
            Volume: long.Parse(dto.Volume!, CultureInfo.InvariantCulture),
            LatestTradingDay: DateOnly.Parse(dto.LatestTradingDay!, CultureInfo.InvariantCulture),
            PreviousClose: decimal.Parse(dto.PreviousClose!, CultureInfo.InvariantCulture),
            Change: decimal.Parse(dto.Change!, CultureInfo.InvariantCulture),
            ChangePercent: decimal.Parse(dto.ChangePercent!.TrimEnd('%'), CultureInfo.InvariantCulture),
            FetchedAtUtc: DateTimeOffset.UtcNow);
    }
}