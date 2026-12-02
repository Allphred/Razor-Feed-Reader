using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using RssAgregator.Web.Models;

namespace RssAgregator.Web.Services;

/// <summary>
/// Clase de servicios que centraliza TODAS las llamadas a la Web API.
/// Recibe por inyección de dependencias el HttpClient y la configuración (appsettings.json).
/// </summary>
public class RssApiService : IRssApiService
{
    public const string MensajeSinConexion =
        "No se pudo conectar con la API. Verifique que esté en ejecución y que ApiSettings:BaseUrl sea correcta.";

    // JsonSerializerDefaults.Web = camelCase y lectura sin distinguir mayúsculas.
    // Los nulos se omiten al escribir para que PATCH envíe solo lo que cambió.
    private static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public RssApiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        // Lee ApiSettings:BaseUrl de appsettings.json y quita la «/» final para armar rutas.
        var url = config["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException("Falta ApiSettings:BaseUrl en appsettings.json.");
        _baseUrl = url.TrimEnd('/');
    }

    // ---------- Lecturas ----------

    public async Task<List<Article>> GetArticulosAsync(string estado = "new", string? categoria = null)
    {
        var url = $"{_baseUrl}/articles?status={Uri.EscapeDataString(estado)}";
        if (!string.IsNullOrWhiteSpace(categoria))
            url += $"&category={Uri.EscapeDataString(categoria)}";

        using var respuesta = await _http.GetAsync(url);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<List<Article>>(OpcionesJson) ?? new();
    }

    public async Task<List<Feed>> GetFuentesAsync()
    {
        using var respuesta = await _http.GetAsync($"{_baseUrl}/feeds");
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<List<Feed>>(OpcionesJson) ?? new();
    }

    public async Task<Feed?> GetFuenteAsync(int id)
    {
        using var respuesta = await _http.GetAsync($"{_baseUrl}/feeds/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound) return null;
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<Feed>(OpcionesJson);
    }

    // ---------- Escrituras ----------

    public Task<ApiResultado> ActualizarArticuloAsync(int id, ArticuloPatch cambios) =>
        EnviarAsync(
            () => _http.PatchAsync($"{_baseUrl}/articles/{id}", JsonContent.Create(cambios, options: OpcionesJson)),
            "Artículo actualizado.");

    public Task<ApiResultado> CrearFuenteAsync(Feed fuente) =>
        EnviarAsync(
            () => _http.PostAsync($"{_baseUrl}/feeds", JsonContent.Create(fuente, options: OpcionesJson)),
            "Fuente agregada.");

    public Task<ApiResultado> ActualizarFuenteAsync(Feed fuente) =>
        EnviarAsync(
            () => _http.PutAsync($"{_baseUrl}/feeds/{fuente.Id}", JsonContent.Create(fuente, options: OpcionesJson)),
            "Fuente actualizada.");

    public Task<ApiResultado> EliminarFuenteAsync(int id) =>
        EnviarAsync(() => _http.DeleteAsync($"{_baseUrl}/feeds/{id}"), "Fuente eliminada junto con sus artículos.");

    public async Task<ApiResultado> RefrescarFuenteAsync(int id)
    {
        try
        {
            using var respuesta = await _http.PostAsync($"{_baseUrl}/feeds/{id}/refresh", null);
            if (!respuesta.IsSuccessStatusCode)
                return new ApiResultado(false, await LeerErrorAsync(respuesta));

            // La API responde { feedId, articulosNuevos }.
            var json = await respuesta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var nuevos = doc.RootElement.TryGetProperty("articulosNuevos", out var n) ? n.GetInt32() : 0;
            return new ApiResultado(true, $"Fuente actualizada: {nuevos} artículo(s) nuevo(s).", nuevos);
        }
        catch (HttpRequestException) { return new ApiResultado(false, MensajeSinConexion); }
        catch (TaskCanceledException) { return new ApiResultado(false, "La API tardó demasiado en responder."); }
    }

    public async Task<ApiResultado> RefrescarTodasAsync()
    {
        var fuentes = await GetFuentesAsync();
        var nuevos = 0;
        var fallidas = 0;

        foreach (var fuente in fuentes)
        {
            var resultado = await RefrescarFuenteAsync(fuente.Id);
            if (resultado.Exito) nuevos += resultado.Nuevos;
            else fallidas++;
        }

        var mensaje = $"Actualización terminada: {nuevos} artículo(s) nuevo(s)";
        if (fallidas > 0)
            mensaje += $", {fallidas} fuente(s) con error.";
        else
            mensaje += ".";

        return new ApiResultado(fallidas == 0, mensaje, nuevos);
    }

    // ---------- Utilidades privadas ----------

    /// <summary>Ejecuta una petición de escritura y traduce la respuesta a un ApiResultado.</summary>
    private static async Task<ApiResultado> EnviarAsync(Func<Task<HttpResponseMessage>> peticion, string mensajeExito)
    {
        try
        {
            using var respuesta = await peticion();
            return respuesta.IsSuccessStatusCode
                ? new ApiResultado(true, mensajeExito)
                : new ApiResultado(false, await LeerErrorAsync(respuesta));
        }
        catch (HttpRequestException) { return new ApiResultado(false, MensajeSinConexion); }
        catch (TaskCanceledException) { return new ApiResultado(false, "La API tardó demasiado en responder."); }
    }

    /// <summary>
    /// Extrae un mensaje legible del error. La API puede responder { "error": "..." },
    /// un ProblemDetails (con «title») o texto plano (por ejemplo el 409 de URL duplicada).
    /// </summary>
    private static async Task<string> LeerErrorAsync(HttpResponseMessage respuesta)
    {
        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(cuerpo))
            return $"La API respondió con el código {(int)respuesta.StatusCode}.";

        try
        {
            using var doc = JsonDocument.Parse(cuerpo);
            var raiz = doc.RootElement;
            if (raiz.ValueKind == JsonValueKind.String) return raiz.GetString() ?? cuerpo;
            if (raiz.ValueKind == JsonValueKind.Object)
            {
                if (raiz.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String) return e.GetString()!;
                if (raiz.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String) return t.GetString()!;
            }
        }
        catch (JsonException)
        {
            // No era JSON: se devuelve el texto tal cual.
        }
        return cuerpo;
    }
}
