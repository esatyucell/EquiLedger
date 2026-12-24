using System;
using System.Collections.Generic;
using System.Text;

namespace EquiLedger.API.MarketData
{
    public sealed record StockQuote(
     string Symbol,
     decimal Open,
     decimal High,
     decimal Low,
     decimal Price,
     long Volume,
     DateOnly LatestTradingDay,
     decimal PreviousClose,
     decimal Change,
     decimal ChangePercent,
     DateTimeOffset FetchedAtUtc);
}
