namespace RssAgregator.Web.Models;

/// <summary>
/// Resultado de una operación de escritura contra la API.
/// </summary>
/// <param name="Exito">true si la API respondió con éxito.</param>
/// <param name="Mensaje">Texto listo para mostrar al usuario.</param>
/// <param name="Nuevos">Solo al refrescar un feed: cantidad de artículos nuevos.</param>
public record ApiResultado(bool Exito, string Mensaje = "", int Nuevos = 0);
