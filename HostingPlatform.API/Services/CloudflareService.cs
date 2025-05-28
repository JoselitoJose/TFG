using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

public class CloudflareService
{
    private readonly HttpClient _http;
    private readonly string _zoneId;
    private readonly string _zoneName;

    public CloudflareService(HttpClient http, IConfiguration cfg)
    {
        _http = http;
        _zoneId = cfg["Cloudflare:ZoneId"]!;
        _zoneName = cfg["Cloudflare:ZoneName"]!;
    }

    public async Task<bool> CreateUserSubdomainAsync(string prefix)
    {
        var sub = prefix.ToLower() + "." + _zoneName;
        var body = new
        {
            type = "CNAME",
            name = sub,
            content = _zoneName,
            ttl = 3600,
            proxied = false
        };

        var resp = await _http.PostAsJsonAsync(
            $"zones/{_zoneId}/dns_records",
            body
        );

        if (!resp.IsSuccessStatusCode)
        {
            // Esto te devolverá el error completo que da Cloudflare
            var text = await resp.Content.ReadAsStringAsync();
            throw new Exception(
                $"Cloudflare API {(int)resp.StatusCode} {resp.StatusCode}: {text}"
            );
        }

        var result = await resp.Content.ReadFromJsonAsync<CloudflareResponse>();
        if (result == null || !result.Success)
        {
            throw new Exception(
                "Cloudflare responded success=false: " +
                System.Text.Json.JsonSerializer.Serialize(result?.Errors)
            );
        }

        return true;
    }

    // Clase para deserializar la respuesta mínima de Cloudflare
    private class CloudflareResponse
    {
        public bool Success { get; set; }
        public object[] Errors { get; set; } = Array.Empty<object>();
    }
}
