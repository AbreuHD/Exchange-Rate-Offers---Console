namespace ExchangeRateOffers.Console.Models;

public class GenericResponse<T>
{
    public T? Payload { get; set; }
    public int Statuscode { get; set; }
    public string Message { get; set; } = string.Empty;
}

