using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TestMaker.Core.Config;

namespace TestMaker.Core.AI;

public class LlmException : Exception
{
    public LlmException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>A large language model that answers with a JSON object.</summary>
public interface ILlmClient
{
    string ProviderName { get; }
    Task<string> CompleteJsonAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);
}

public static class LlmClientFactory
{
    // One HttpClient for the whole app (recommended: avoids socket exhaustion)
    internal static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(120) };

    public static ILlmClient Create(AppSettings s)
    {
        string key = s.ActiveApiKey;
        if (string.IsNullOrWhiteSpace(key))
            throw new LlmException($"No {s.AiProvider} API key is set. Add it in Settings > AI.");
        return s.IsOpenAi
            ? new OpenAiClient(key.Trim(), s.OpenAiModel.Trim())
            : new GeminiClient(key.Trim(), s.GeminiModel.Trim());
    }
}

/// <summary>OpenAI Chat Completions API with JSON output mode.</summary>
public sealed class OpenAiClient : ILlmClient
{
    private readonly string _key, _model;
    public OpenAiClient(string apiKey, string model) { _key = apiKey; _model = model; }
    public string ProviderName => $"OpenAI ({_model})";

    public async Task<string> CompleteJsonAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        var body = new JsonObject
        {
            ["model"] = _model,
            ["response_format"] = new JsonObject { ["type"] = "json_object" },
            ["messages"] = new JsonArray
            {
                new JsonObject { ["role"] = "system", ["content"] = systemPrompt },
                new JsonObject { ["role"] = "user", ["content"] = userPrompt }
            }
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _key);
        req.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");

        string json = await LlmHttp.SendAsync(req, "OpenAI", ct);
        try
        {
            using var doc = JsonDocument.Parse(json);
            var choice = doc.RootElement.GetProperty("choices")[0];
            string? finish = choice.TryGetProperty("finish_reason", out var f) ? f.GetString() : null;
            string content = choice.GetProperty("message").GetProperty("content").GetString() ?? "";
            if (finish == "length") throw new LlmException("The AI response was cut off. Ask for fewer questions and try again.");
            return content;
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException or JsonException)
        {
            throw new LlmException("Unexpected response from OpenAI.", ex);
        }
    }
}

/// <summary>Google Gemini generateContent API with JSON output mode.</summary>
public sealed class GeminiClient : ILlmClient
{
    private readonly string _key, _model;
    public GeminiClient(string apiKey, string model) { _key = apiKey; _model = model; }
    public string ProviderName => $"Gemini ({_model})";

    public async Task<string> CompleteJsonAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        var body = new JsonObject
        {
            ["systemInstruction"] = new JsonObject
            {
                ["parts"] = new JsonArray { new JsonObject { ["text"] = systemPrompt } }
            },
            ["contents"] = new JsonArray
            {
                new JsonObject
                {
                    ["role"] = "user",
                    ["parts"] = new JsonArray { new JsonObject { ["text"] = userPrompt } }
                }
            },
            ["generationConfig"] = new JsonObject { ["responseMimeType"] = "application/json" }
        };

        string url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(_model)}:generateContent";
        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        req.Headers.Add("x-goog-api-key", _key);   // key in a header, not in the URL
        req.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");

        string json = await LlmHttp.SendAsync(req, "Gemini", ct);
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                string why = doc.RootElement.TryGetProperty("promptFeedback", out var fb) ? fb.ToString() : "no candidates";
                throw new LlmException("Gemini returned no answer (" + why + ").");
            }
            var cand = candidates[0];
            string? finish = cand.TryGetProperty("finishReason", out var f) ? f.GetString() : null;
            if (finish == "MAX_TOKENS") throw new LlmException("The AI response was cut off. Ask for fewer questions and try again.");

            var sb = new StringBuilder();
            foreach (var part in cand.GetProperty("content").GetProperty("parts").EnumerateArray())
            {
                bool isThought = part.TryGetProperty("thought", out var t) && t.ValueKind == JsonValueKind.True;
                if (!isThought && part.TryGetProperty("text", out var text)) sb.Append(text.GetString());
            }
            return sb.ToString();
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException or JsonException)
        {
            throw new LlmException("Unexpected response from Gemini.", ex);
        }
    }
}

internal static class LlmHttp
{
    public static async Task<string> SendAsync(HttpRequestMessage req, string provider, CancellationToken ct)
    {
        HttpResponseMessage resp;
        try
        {
            resp = await LlmClientFactory.Http.SendAsync(req, ct);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new LlmException($"{provider} took too long to answer. Try again.");
        }
        catch (HttpRequestException ex)
        {
            throw new LlmException($"Could not reach {provider}. Check the internet connection. ({ex.Message})", ex);
        }

        using (resp)
        {
            string text = await resp.Content.ReadAsStringAsync(ct);
            if (resp.IsSuccessStatusCode) return text;

            string detail = ExtractError(text);
            throw resp.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                    new LlmException($"{provider} rejected the API key. Check it in Settings. {detail}"),
                HttpStatusCode.TooManyRequests =>
                    new LlmException($"{provider} rate limit or quota reached. Wait a minute or check your plan. {detail}"),
                HttpStatusCode.NotFound =>
                    new LlmException($"{provider} model not found. Check the model name in Settings. {detail}"),
                _ => new LlmException($"{provider} error {(int)resp.StatusCode}: {detail}")
            };
        }
    }

    private static string ExtractError(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0) root = root[0];
            if (root.TryGetProperty("error", out var err) && err.TryGetProperty("message", out var msg))
                return msg.GetString() ?? "";
        }
        catch (JsonException) { }
        return body.Length > 300 ? body[..300] : body;
    }
}

/// <summary>Pulls the JSON object out of a model reply, tolerating ```json fences or extra text.</summary>
public static class JsonReply
{
    public static JsonDocument Parse(string reply)
    {
        string s = reply.Trim();
        int start = s.IndexOf('{');
        int end = s.LastIndexOf('}');
        if (start < 0 || end <= start) throw new LlmException("The AI did not return JSON. Try again.");
        try
        {
            return JsonDocument.Parse(s[start..(end + 1)]);
        }
        catch (JsonException ex)
        {
            throw new LlmException("The AI returned malformed JSON. Try again.", ex);
        }
    }

    public static string? GetString(this JsonElement e, string name) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v)
            ? v.ValueKind == JsonValueKind.String ? v.GetString() : v.ValueKind == JsonValueKind.Number ? v.GetRawText() : null
            : null;
}
