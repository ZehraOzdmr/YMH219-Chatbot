using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot;

/// <summary>Yerel Ollama servisiyle sohbet eder ve konuşma geçmişini tutar. Arayüzden bağımsızdır.</summary>
public class ChatServisi : IDisposable
{
    private const string Adres = "http://localhost:11434/api/chat";
    public const int MaksimumGecmis = 20;

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(2) };
    private readonly List<Mesaj> _gecmis = new();

    /// <summary>Kullanılan model adı.</summary>
    public string Model { get; set; } = "gemma3:1b";

    /// <summary>Botun rolünü belirleyen sistem talimatı.</summary>
    public string SistemTalimati { get; set; } =
        "Sen Nesne Tabanlı Programlama dersine yardımcı bir ders asistanısın. " +
        "Kısa, anlaşılır ve Türkçe cevap ver.";

    /// <summary>Şimdiye kadarki konuşma (bağlam).</summary>
    public IReadOnlyList<Mesaj> Gecmis => _gecmis;

    public void GecmisiTemizle() => _gecmis.Clear();

    public async Task<string> GonderAsync(string kullaniciMesaji, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            throw new ChatHatasi("Lütfen bir mesaj yazın.");

        kullaniciMesaji = kullaniciMesaji.Trim();

        // İstek: sistem talimatı + önceki konuşma + yeni mesaj
        var istekMesajlari = new List<Mesaj>();
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            istekMesajlari.Add(new Mesaj(Roller.Sistem, SistemTalimati));
        istekMesajlari.AddRange(_gecmis);
        istekMesajlari.Add(new Mesaj(Roller.Kullanici, kullaniciMesaji));

        string istekJson = JsonSerializer.Serialize(new
        {
            model = Model,
            messages = istekMesajlari,
            stream = false
        });

        string cevapJson;
        try
        {
            using var icerik = new StringContent(istekJson, Encoding.UTF8, "application/json");
            using HttpResponseMessage cevap = await _http.PostAsync(Adres, icerik, iptal);
            cevapJson = await cevap.Content.ReadAsStringAsync(iptal);

            if (!cevap.IsSuccessStatusCode)
                throw new ChatHatasi(HataMesajiOlustur((int)cevap.StatusCode, cevapJson));
        }
        catch (HttpRequestException ex)
        {
            throw new ChatHatasi(
                "Ollama'ya bağlanılamadı. Ollama'nın çalıştığından emin olun " +
                "(saatin yanındaki simge) ve tekrar deneyin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatHatasi("Model zamanında cevap vermedi. Tekrar deneyin.", ex);
        }

        string yanit = YaniOku(cevapJson);

        // Sadece başarılı olursa geçmişe ekle
        _gecmis.Add(new Mesaj(Roller.Kullanici, kullaniciMesaji));
        _gecmis.Add(new Mesaj(Roller.Asistan, yanit));
        while (_gecmis.Count > MaksimumGecmis)
            _gecmis.RemoveAt(0);

        return yanit;
    }

    private string HataMesajiOlustur(int kod, string json)
    {
        if (kod == 404)
            return $"'{Model}' modeli bulunamadı. PowerShell'de 'ollama pull {Model}' komutuyla indirin.";

        string ayrinti = string.Empty;
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            if (belge.RootElement.ValueKind == JsonValueKind.Object &&
                belge.RootElement.TryGetProperty("error", out JsonElement hata) &&
                hata.ValueKind == JsonValueKind.String)
            {
                ayrinti = hata.GetString() ?? string.Empty;
            }
        }
        catch (JsonException)
        {
            // Cevap JSON değilse ayrıntı olmadan devam et
        }

        return string.IsNullOrWhiteSpace(ayrinti)
            ? $"Ollama hata verdi (HTTP {kod})."
            : $"Ollama hata verdi (HTTP {kod}): {ayrinti}";
    }

    /// <summary>Ollama'nın JSON cevabından botun metnini çıkarır.</summary>
    private static string YaniOku(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            if (kok.ValueKind == JsonValueKind.Object &&
                kok.TryGetProperty("message", out JsonElement mesaj) &&
                mesaj.ValueKind == JsonValueKind.Object &&
                mesaj.TryGetProperty("content", out JsonElement metin) &&
                metin.ValueKind == JsonValueKind.String)
            {
                string yanit = metin.GetString()?.Trim() ?? string.Empty;
                if (yanit.Length > 0)
                    return yanit;
            }

            throw new ChatHatasi("Modelden boş ya da beklenmeyen bir cevap geldi.");
        }
        catch (JsonException ex)
        {
            throw new ChatHatasi("Ollama'dan gelen cevap okunamadı.", ex);
        }
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}