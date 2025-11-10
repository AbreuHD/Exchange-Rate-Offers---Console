namespace ExchangeRateOffers.Console.Models;
public class ExchangeResults
{
    public string ProviderName { get; set; } = string.Empty;
    public string ExchangePair { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal ConvertedAmount { get; set; }
}

