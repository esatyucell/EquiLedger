namespace EquiLedger.API.MarketData;

public interface IMarketDataProvider
{
    Task<StockQuote?> GetQuoteAsync(string symbol, CancellationToken ct = default);
}