using System.Text.Json.Serialization;

namespace YMH219_Chatbot;

/// <summary>Sohbetteki bir mesaj. Rol: system, user veya assistant.</summary>
public record Mesaj(
    [property: JsonPropertyName("role")] string Rol,
    [property: JsonPropertyName("content")] string Icerik);

/// <summary>Mesaj rollerinin sabit adları (Ollama bu adları bekler).</summary>
public static class Roller
{
    public const string Sistem = "system";
    public const string Kullanici = "user";
    public const string Asistan = "assistant";
}

/// <summary>Kullanıcıya göstermeye uygun, anlaşılır mesaj taşıyan sohbet hatası.</summary>
public class ChatHatasi : Exception
{
    public ChatHatasi(string mesaj) : base(mesaj) { }

    public ChatHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
}