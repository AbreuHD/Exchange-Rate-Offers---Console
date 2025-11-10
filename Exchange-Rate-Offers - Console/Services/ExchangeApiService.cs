using System.Text;
using System.Text.Json;
using ExchangeRateOffers.Console.Models;

namespace ExchangeRateOffers.Console.Services;

public class ExchangeApiService(string baseUrl)
{
    private readonly HttpClient _httpClient = new();
    private readonly string _baseUrl = baseUrl;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<GenericResponse<ExchangeResults>> GetBestOfferAsync(ExchangeRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/best-offer", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new GenericResponse<ExchangeResults>
                {
                    Statuscode = (int)response.StatusCode,
                    Message = $"Error: {responseContent}",
                    Payload = null
                };
            }

            var result = JsonSerializer.Deserialize<GenericResponse<ExchangeResults>>(responseContent, _jsonOptions);
            return result ?? new GenericResponse<ExchangeResults>
            {
                Statuscode = 500,
                Message = "Error al deserializar la respuesta",
                Payload = null
            };
        }
        catch (HttpRequestException ex)
        {
            return new GenericResponse<ExchangeResults>
            {
                Statuscode = 0,
                Message = $"Error de conexion: {ex.Message}. Asegurate de que la API este ejecutandose en {_baseUrl}",
                Payload = null
            };
        }
        catch (Exception ex)
        {
            return new GenericResponse<ExchangeResults>
            {
                Statuscode = 500,
                Message = $"Error inesperado: {ex.Message}",
                Payload = null
            };
        }
    }

    public async Task<GenericResponse<List<ExchangeResults>>> GetAllRatesAsync(ExchangeRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/rates", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new GenericResponse<List<ExchangeResults>>
                {
                    Statuscode = (int)response.StatusCode,
                    Message = $"Error: {responseContent}",
                    Payload = null
                };
            }

            var result = JsonSerializer.Deserialize<GenericResponse<List<ExchangeResults>>>(responseContent, _jsonOptions);
            return result ?? new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 500,
                Message = "Error al deserializar la respuesta",
                Payload = null
            };
        }
        catch (HttpRequestException ex)
        {
            return new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 0,
                Message = $"Error de conexion: {ex.Message}. Asegurate de que la API este ejecutandose en {_baseUrl}",
                Payload = null
            };
        }
        catch (Exception ex)
        {
            return new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 500,
                Message = $"Error inesperado: {ex.Message}",
                Payload = null
            };
        }
    }

    public async Task<GenericResponse<List<ExchangeResults>>> GetRateListAsync(List<ExchangeRequest> requests)
    {
        try
        {
            var json = JsonSerializer.Serialize(requests, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/rate-list", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new GenericResponse<List<ExchangeResults>>
                {
                    Statuscode = (int)response.StatusCode,
                    Message = $"Error: {responseContent}",
                    Payload = null
                };
            }

            var result = JsonSerializer.Deserialize<GenericResponse<List<ExchangeResults>>>(responseContent, _jsonOptions);
            return result ?? new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 500,
                Message = "Error al deserializar la respuesta",
                Payload = null
            };
        }
        catch (HttpRequestException ex)
        {
            return new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 0,
                Message = $"Error de conexion: {ex.Message}. Asegurate de que la API este ejecutandose en {_baseUrl}",
                Payload = null
            };
        }
        catch (Exception ex)
        {
            return new GenericResponse<List<ExchangeResults>>
            {
                Statuscode = 500,
                Message = $"Error inesperado: {ex.Message}",
                Payload = null
            };
        }
    }
}

