using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RssAgregator.Web.Models;
using RssAgregator.Web.Services;

namespace RssAgregator.Web.Pages.Fuentes;

/// <summary>
/// Administración de fuentes RSS: listar, agregar, actualizar (descargar artículos) y eliminar.
/// </summary>
public class IndexModel : PageModel
{
    private readonly IRssApiService _api;

    public IndexModel(IRssApiService api)
    {
        _api = api;
    }

    // ---- .cshtml.cs  ->  .cshtml ----
    public List<Feed> Fuentes { get; private set; } = new();
    public List<string> Categorias { get; private set; } = new();

    // ---- .cshtml  ->  .cshtml.cs ----
    // Los campos del formulario «Agregar fuente» llegan aquí con asp-for="NuevaFuente.XXX".
    [BindProperty]
    public Feed NuevaFuente { get; set; } = new();

    public async Task OnGetAsync() => await CargarAsync();

    public async Task<IActionResult> OnPostCrearAsync()
    {
        // Valida las anotaciones de Feed (Required, Url...).
        if (!ModelState.IsValid)
        {
            await CargarAsync();
            return Page(); // Mantiene lo escrito y muestra los errores.
        }

        var resultado = await _api.CrearFuenteAsync(NuevaFuente);
        if (!resultado.Exito)
        {
            // Errores de la API (categoría no permitida, URL duplicada...).
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            await CargarAsync();
            return Page();
        }

        TempData["Mensaje"] = $"Fuente «{NuevaFuente.Name}» agregada. Use «Actualizar» para traer sus artículos.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEliminarAsync(int id)
    {
        var resultado = await _api.EliminarFuenteAsync(id);
        TempData[resultado.Exito ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRefrescarAsync(int id)
    {
        var resultado = await _api.RefrescarFuenteAsync(id);
        TempData[resultado.Exito ? "Mensaje" : "Error"] = resultado.Mensaje;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRefrescarTodasAsync()
    {
        try
        {
            var resultado = await _api.RefrescarTodasAsync();
            TempData[resultado.Exito ? "Mensaje" : "Error"] = resultado.Mensaje;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = RssApiService.MensajeSinConexion;
        }
        return RedirectToPage();
    }

    private async Task CargarAsync()
    {
        try
        {
            Fuentes = await _api.GetFuentesAsync();
            Categorias = Fuentes
                .Select(f => f.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = RssApiService.MensajeSinConexion;
        }
    }
}
