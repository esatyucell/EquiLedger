using EquiLedger.API.MarketData;
using EquiLedger.API.MarketData.AlphaVantageConcrete;
using EquiLedger.API.Options;

var builder = WebApplication.CreateBuilder(args);

// 1. appsettings.json + user-secrets -> optionsAPI eşlemesi
builder.Services.Configure<optionsAPI>(
    builder.Configuration.GetSection(optionsAPI.SectionName));

// 2. Typed HttpClient kaydı (IHttpClientFactory arkada yönetir)
builder.Services.AddHttpClient<IMarketDataProvider, AlphaVantageClient>();

var app = builder.Build();

// 3. Breakpoint koyup deneyeceğin tek uç nokta
app.MapGet("/api/market/{symbol}", async (
    string symbol,
    IMarketDataProvider marketDataProvider,
    CancellationToken ct) =>
{
    var quote = await marketDataProvider.GetQuoteAsync(symbol, ct);
    return quote is null ? Results.NotFound() : Results.Ok(quote);
});

app.Run();