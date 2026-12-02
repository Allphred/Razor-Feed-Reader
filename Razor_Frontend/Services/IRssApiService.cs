using RssAgregator.Web.Models;

namespace RssAgregator.Web.Services;

/// <summary>
/// Contrato del servicio que habla con la Web API. Las páginas dependen de esta
/// interfaz (no de la clase concreta), lo que facilita el mantenimiento y las pruebas.
/// </summary>
public interface IRssApiService
{
    // Lecturas: lanzan HttpRequestException si la API no responde.
    Task<List<Article>> GetArticulosAsync(string estado = "new", string? categoria = null);
    Task<List<Feed>> GetFuentesAsync();
    Task<Feed?> GetFuenteAsync(int id);

    // Escrituras: nunca lanzan por fallos de red; devuelven un ApiResultado.
    Task<ApiResultado> ActualizarArticuloAsync(int id, ArticuloPatch cambios);
    Task<ApiResultado> CrearFuenteAsync(Feed fuente);
    Task<ApiResultado> ActualizarFuenteAsync(Feed fuente);
    Task<ApiResultado> EliminarFuenteAsync(int id);
    Task<ApiResultado> RefrescarFuenteAsync(int id);
    Task<ApiResultado> RefrescarTodasAsync();
}
