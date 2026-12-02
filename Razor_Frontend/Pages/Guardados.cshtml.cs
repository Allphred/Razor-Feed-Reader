using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RssAgregator.Web.Models;
using RssAgregator.Web.Services;

namespace RssAgregator.Web.Pages;

/// <summary>
/// Lista «Leer más tarde»: artículos con IsSaved = true.
/// </summary>
public class GuardadosModel : PageModel
{
    private readonly IRssApiService _api;

    public GuardadosModel(IRssApiService api)
    {
        _api = api;
    }

    public List<Article> Articulos { get; private set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Articulos = await _api.GetArticulosAsync("saved");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = RssApiService.MensajeSinConexion;
        }
    }

    public async Task<IActionResult> OnPostQuitarAsync(int id)
    {
        var resultado = await _api.ActualizarArticuloAsync(id, new ArticuloPatch { IsSaved = false });
        TempData[resultado.Exito ? "Mensaje" : "Error"] = resultado.Exito
            ? "Quitado de «Leer más tarde»."
            : resultado.Mensaje;
        return RedirectToPage();
    }
}
