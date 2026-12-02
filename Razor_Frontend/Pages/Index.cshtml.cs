using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RssAgregator.Web.Helpers;
using RssAgregator.Web.Models;
using RssAgregator.Web.Services;

namespace RssAgregator.Web.Pages;

/// <summary>
/// Portada (landing page): lista de artículos nuevos con filtros por categoría y fuente.
/// </summary>
public class IndexModel : PageModel
{
    private readonly IRssApiService _api;

    // Inyección de dependencias: ASP.NET Core entrega el servicio registrado en Program.cs.
    public IndexModel(IRssApiService api)
    {
        _api = api;
    }

    // ---- .cshtml  ->  .cshtml.cs ----
    // SupportsGet = true: se llenan desde la URL (?Categoria=...&FuenteId=...) al enviar el formulario de filtros.
    [BindProperty(SupportsGet = true)]
    public string? Categoria { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? FuenteId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Periodo { get; set; } = "hoy";

    // ---- .cshtml.cs  ->  .cshtml ----
    public List<Article> Articulos { get; private set; } = new();
    public Article? Destacado { get; private set; }
    public List<Feed> Fuentes { get; private set; } = new();
    public List<string> Categorias { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Periodo = (string.IsNullOrWhiteSpace(Periodo) ? "hoy" : Periodo.Trim().ToLowerInvariant()) switch
        {
            "ayer" => "ayer",
            "semana" => "semana",
            _ => "hoy"
        };

        try
        {
            Fuentes = await _api.GetFuentesAsync();
            Categorias = Fuentes
                .Select(f => f.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            // La API filtra por estado y categoría; fuente y período se aplican aquí.
            var articulos = await _api.GetArticulosAsync("new", Categoria);
            var hoy = DateTime.Today;
            var ayer = hoy.AddDays(-1);
            var inicioSemana = hoy.AddDays(-(((int)hoy.DayOfWeek + 6) % 7));

            Articulos = articulos
                .Where(a =>
                {
                    var fecha = Utilidades.FechaLocal(a.PublishedDate).Date;
                    var coincidePeriodo = Periodo switch
                    {
                        "ayer" => fecha == ayer,
                        "semana" => fecha >= inicioSemana && fecha <= hoy,
                        _ => fecha == hoy
                    };
                    return coincidePeriodo && (!FuenteId.HasValue || a.FeedId == FuenteId.Value);
                })
                .ToList();

            var destacado = Articulos.FirstOrDefault(a => Utilidades.ExtraerImagen(a.Description) is not null)
                ?? Articulos.FirstOrDefault();
            Destacado = destacado;
            if (destacado is not null)
            {
                Articulos.Remove(destacado);
                Articulos.Insert(0, destacado);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = RssApiService.MensajeSinConexion;
        }
    }

    // Handlers personalizados: se invocan con asp-page-handler="Guardar", "Quitar", "Descartar".
    public Task<IActionResult> OnPostGuardarAsync(int id) =>
        CambiarAsync(id, new ArticuloPatch { IsSaved = true }, "Guardado en «Leer más tarde».");

    public Task<IActionResult> OnPostQuitarAsync(int id) =>
        CambiarAsync(id, new ArticuloPatch { IsSaved = false }, "Quitado de «Leer más tarde».");

    public Task<IActionResult> OnPostDescartarAsync(int id) =>
        CambiarAsync(id, new ArticuloPatch { IsDiscarded = true }, "Artículo descartado.");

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

        return RedirectToPage(new { Periodo, Categoria, FuenteId });
    }

    private async Task<IActionResult> CambiarAsync(int id, ArticuloPatch cambios, string mensajeExito)
    {
        var resultado = await _api.ActualizarArticuloAsync(id, cambios);
        TempData[resultado.Exito ? "Mensaje" : "Error"] = resultado.Exito ? mensajeExito : resultado.Mensaje;

        // Se vuelve a la portada conservando los filtros.
        return RedirectToPage(new { Periodo, Categoria, FuenteId });
    }
}
