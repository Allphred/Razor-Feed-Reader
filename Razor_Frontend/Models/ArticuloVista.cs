namespace RssAgregator.Web.Models;

/// <summary>
/// Datos que la página PADRE entrega a la vista parcial HIJA (_Articulo.cshtml).
/// </summary>
/// <param name="Articulo">Artículo a dibujar.</param>
/// <param name="Numero">Posición en la lista (se conserva por compatibilidad).</param>
/// <param name="EsGuardados">true si se dibuja dentro de la página «Leer más tarde».</param>
/// <param name="EsDestacado">true si es la nota principal de la portada.</param>
public record ArticuloVista(Article Articulo, int Numero, bool EsGuardados, bool EsDestacado = false);
