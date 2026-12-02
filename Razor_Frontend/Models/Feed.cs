using System.ComponentModel.DataAnnotations;

namespace RssAgregator.Web.Models;

/// <summary>
/// Fuente RSS registrada en la API. Refleja la entidad Feed del backend.
/// Las anotaciones validan el formulario antes de llamar a la API.
/// </summary>
public class Feed
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Escriba el nombre de la fuente.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Escriba la dirección del RSS.")]
    [Url(ErrorMessage = "Escriba una URL válida que empiece con http:// o https://.")]
    [Display(Name = "Dirección del RSS")]
    public string Url { get; set; } = "";

    [Required(ErrorMessage = "Escriba una categoría.")]
    [Display(Name = "Categoría")]
    public string Category { get; set; } = "";
}
