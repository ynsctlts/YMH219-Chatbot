using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatbot;

internal sealed class ChatServisi(HttpClient istemci)
{
    private sealed record Mesaj(string Role, string Content);
    private sealed record Istek(string Model, IReadOnlyList<Mesaj> Messages, bool Stream);
    private sealed record Yanit(Mesaj? Message);

    private const int TurSiniri = 8;
    private static readonly Mesaj Rol = new("system",
        "Türkçe konuşan bir ders asistanısın. Kısa, anlaşılır cevap ver. Bilmediğin konuları açıkça belirt.");
    private readonly List<Mesaj> gecmis = [];

    internal void Temizle() => gecmis.Clear();

    internal async Task<string> GonderAsync(string model, string metin, CancellationToken iptal)
    {
        var kullanici = new Mesaj("user", metin);
        List<Mesaj> baglam = [Rol, .. gecmis, kullanici];
        using var yanit = await istemci.PostAsJsonAsync("api/chat", new Istek(model, baglam, false), iptal);
        if (yanit.StatusCode == HttpStatusCode.NotFound)
            throw new InvalidOperationException($"Model bulunamadı. Terminalde ollama pull {model} çalıştırın.");
        if (!yanit.IsSuccessStatusCode)
            throw new InvalidOperationException($"Ollama isteği tamamlayamadı (HTTP {(int)yanit.StatusCode}).");

        var veri = await yanit.Content.ReadFromJsonAsync<Yanit>(cancellationToken: iptal);
        if (veri?.Message is not { Role: "assistant" } mesaj || string.IsNullOrWhiteSpace(mesaj.Content))
            throw new JsonException("Asistan mesajı eksik.");

        gecmis.Add(kullanici);
        gecmis.Add(mesaj);
        if (gecmis.Count > TurSiniri * 2)
            gecmis.RemoveRange(0, gecmis.Count - TurSiniri * 2);
        return mesaj.Content.Trim();
    }
}
