using ExchangeRateOffers.Console.Models;
using ExchangeRateOffers.Console.Services;
using Microsoft.Extensions.Configuration;

ExchangeApiService _apiService = null!;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var baseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5260/api/Exchange";
_apiService = new ExchangeApiService(baseUrl);

System.Console.Clear();
PrintHeader();

while (true)
{
    PrintMenu();
    var option = System.Console.ReadLine();

    try
    {
        switch (option)
        {
            case "1":
                await GetBestOffer();
                break;
            case "2":
                await GetAllRates();
                break;
            case "3":
                await GetMultipleRates();
                break;
            case "4":
                System.Console.WriteLine("\n Bye :p");
                return;
            default:
                System.Console.WriteLine("\n Intente poniendo una opcion valida");
                break;
        }
    }
    catch (Exception ex)
    {
        System.Console.WriteLine($"\n Error: {ex.Message}");
    }

    System.Console.WriteLine("\nPresiona cualquier tecla para continuar...");
    System.Console.ReadKey();
    System.Console.Clear();
    PrintHeader();
}

void PrintHeader()
{
    System.Console.ForegroundColor = ConsoleColor.Cyan;
    System.Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
    System.Console.WriteLine("║                  EXCHANGE RATE OFFERS                 ║");
    System.Console.WriteLine("║          Conversion de Divisas en Tiempo Real         ║");
    System.Console.WriteLine("║                    Contratenme :D                     ║");
    System.Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
    System.Console.ResetColor();
    System.Console.WriteLine();
}

void PrintMenu()
{
    System.Console.ForegroundColor = ConsoleColor.Yellow;
    System.Console.WriteLine("═══════════════════ MENU PRINCIPAL ═══════════════════");
    System.Console.ResetColor();
    System.Console.WriteLine();
    System.Console.WriteLine("  1. Obtener la Mejor Oferta");
    System.Console.WriteLine("  2. Obtener Todas las Tasas de Cambio");
    System.Console.WriteLine("  3. Consultar Multiples Conversiones");
    System.Console.WriteLine("  4. Salir");
    System.Console.WriteLine();
    System.Console.Write("Selecciona una opcion: ");
}

async Task GetBestOffer()
{
    System.Console.WriteLine("\n═══════ MEJOR OFERTA DE CAMBIO ═══════\n");

    var request = ReadExchangeRequest();
    if (request == null) return;

    System.Console.WriteLine("\nConsultando...");

    var response = await _apiService.GetBestOfferAsync(request);

    if (response.Statuscode == 200 && response.Payload != null)
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine("\nEncontrada la mejor tasa");
        System.Console.ResetColor();
        PrintExchangeResult(response.Payload);
    }
    else
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"\n {response.Message}");
        System.Console.ResetColor();
    }
}

async Task GetAllRates()
{
    System.Console.WriteLine("\n═══════ TODAS LAS TASAS DE CAMBIO ═══════\n");

    var request = ReadExchangeRequest();
    if (request == null) return;

    System.Console.WriteLine("\nConsultando todas las tasas disponibles...");

    var response = await _apiService.GetAllRatesAsync(request);

    if (response.Statuscode == 200 && response.Payload != null && response.Payload.Count != 0)
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"\nSe encontraron {response.Payload.Count} tasas de cambio:");
        System.Console.ResetColor();

        for (int i = 0; i < response.Payload.Count; i++)
        {
            System.Console.WriteLine($"\n--- Proveedor {i + 1} ---");
            PrintExchangeResult(response.Payload[i]);
        }

        System.Console.WriteLine("\n" + new string('─', 60));
        System.Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine("COMPARACION:");
        System.Console.ResetColor();

        var best = response.Payload.OrderByDescending(r => r.ConvertedAmount).First();
        var worst = response.Payload.OrderBy(r => r.ConvertedAmount).First();

        System.Console.WriteLine($"Mejor: {best.ProviderName} - {best.ConvertedAmount:F2} {request.To}");
        System.Console.WriteLine($"Peor:  {worst.ProviderName} - {worst.ConvertedAmount:F2} {request.To}");
        System.Console.WriteLine($"Diferencia: {(best.ConvertedAmount - worst.ConvertedAmount):F2} {request.To}");
    }
    else
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"\n {response.Message}");
        System.Console.ResetColor();
    }
}

async Task GetMultipleRates()
{
    System.Console.WriteLine("\n═══════ CONSULTAS MULTIPLES ═══════\n");

    System.Console.Write("Cuantas conversiones deseas hacer? (1-10): ");
    if (!int.TryParse(System.Console.ReadLine(), out int count) || count < 1 || count > 10)
    {
        System.Console.WriteLine("Cantidad invalida.");
        return;
    }

    var requests = new List<ExchangeRequest>();

    for (int i = 0; i < count; i++)
    {
        System.Console.WriteLine($"\n--- Conversion {i + 1} ---");
        var request = ReadExchangeRequest();
        if (request == null)
        {
            System.Console.WriteLine("Debes ingresar algo.");
            return;
        }
        requests.Add(request);
    }

    System.Console.WriteLine("\nConsultando...");

    var response = await _apiService.GetRateListAsync(requests);

    if (response.Statuscode == 200 && response.Payload != null && response.Payload.Any())
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"\nSe encontraron {response.Payload.Count} mejores tasas:");
        System.Console.ResetColor();

        decimal totalOriginal = 0;
        decimal totalConverted = 0;

        for (int i = 0; i < response.Payload.Count; i++)
        {
            System.Console.WriteLine($"\n--- Resultado {i + 1} ---");
            PrintExchangeResult(response.Payload[i]);
            totalOriginal += requests[i].Amount;
            totalConverted += response.Payload[i].ConvertedAmount;
        }

        System.Console.WriteLine("\n" + new string('═', 60));
        System.Console.ForegroundColor = ConsoleColor.Yellow;
        System.Console.WriteLine("RESUMEN TOTAL:");
        System.Console.ResetColor();
        System.Console.WriteLine($"Total de consultas: {response.Payload.Count}");
        System.Console.WriteLine($"Monto total a convertir: {totalOriginal:F2}");
        System.Console.WriteLine($"Monto total convertido: {totalConverted:F2}");
    }
    else
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"\n{response.Message}");
        System.Console.ResetColor();
    }
}

ExchangeRequest? ReadExchangeRequest()
{
    try
    {
        System.Console.Write("Moneda origen (ej: USD): ");
        var from = System.Console.ReadLine()?.Trim().ToUpper();
        if (string.IsNullOrEmpty(from) || from.Length != 3)
        {
            System.Console.WriteLine("Codigo de moneda invalido.");
            return null;
        }

        System.Console.Write("Moneda destino (ej: EUR): ");
        var to = System.Console.ReadLine()?.Trim().ToUpper();
        if (string.IsNullOrEmpty(to) || to.Length != 3)
        {
            System.Console.WriteLine("Codigo de moneda invalido.");
            return null;
        }

        System.Console.Write("Cantidad a convertir: ");
        if (!decimal.TryParse(System.Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            System.Console.WriteLine("Cantidad invalida. Debe ser un numero mayor a 0.");
            return null;
        }

        return new ExchangeRequest
        {
            From = from,
            To = to,
            Amount = amount
        };
    }
    catch (Exception ex)
    {
        System.Console.WriteLine($"Error al leer los datos: {ex.Message}");
        return null;
    }
}

void PrintExchangeResult(ExchangeResults result)
{
    System.Console.WriteLine($"Proveedor:       {result.ProviderName}");
    System.Console.WriteLine($"Par de cambio:   {result.ExchangePair}");
    System.Console.WriteLine($"Tasa:            {result.Rate:F6}");
    System.Console.ForegroundColor = ConsoleColor.Green;
    System.Console.WriteLine($"Monto convertido: {result.ConvertedAmount:F2}");
    System.Console.ResetColor();
}
