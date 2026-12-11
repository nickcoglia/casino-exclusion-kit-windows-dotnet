using System.Text.Json;

namespace CasinoExclusion;

public sealed class FaceClient(HttpClient http, IConfiguration config)
{
    public async Task<object> CheckAsync(byte[] probe)
    {
        var referencePath = config["Reference:ImagePath"]
            ?? throw new NotImplementedException("Set Reference:ImagePath in appsettings.json.");

        using var form = new MultipartFormDataContent
        {
            { new ByteArrayContent(await File.ReadAllBytesAsync(referencePath)), "image1", "reference.jpg" },
            { new ByteArrayContent(probe), "image2", "probe.jpg" },
        };

        using var response = await http.PostAsync("/api/v1/faces/compare", form);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var success = body.TryGetProperty("success", out var s) && s.GetBoolean();
        // TODO: read the verdict from result and apply your threshold (see the Face Recognition API reference).
        return new { passed = success, sdk = body };
    }
}
