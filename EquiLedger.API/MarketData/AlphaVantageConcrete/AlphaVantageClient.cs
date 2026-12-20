using EquiLedger.API.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquiLedger.API.MarketData.AlphaVantageConcrete
{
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
            
        }
    }
}
