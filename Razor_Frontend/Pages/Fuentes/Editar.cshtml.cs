using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RssAgregator.Web.Models;
using RssAgregator.Web.Services;

namespace RssAgregator.Web.Pages.Fuentes;

/// <summary>
/// Edición de una fuente (PUT /api/feeds/{id}). El id llega por la ruta: /Fuentes/Editar/3
/// </summary>
public class EditarModel : PageModel
{
    private readonly IRssApiService _api;

    public EditarModel(IRssApiService api)
    {
        _api = api;
    }

    // Va y viene: el GET la llena con los datos actuales; el POST la recibe con lo editado.
    [BindProperty]
    public Feed Fuente { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var fuente = await _api.GetFuenteAsync(id);
            if (fuente is null) return NotFound();
            Fuente = fuente;
            return Page();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            TempData["Error"] = RssApiService.MensajeSinConexion;
            return RedirectToPage("Index");
        }
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid) return Page();

        Fuente.Id = id; // El id se toma de la ruta, no del formulario.
        var resultado = await _api.ActualizarFuenteAsync(Fuente);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return Page();
        }

        TempData["Mensaje"] = $"Fuente «{Fuente.Name}» actualizada.";
        return RedirectToPage("Index");
    }
}
