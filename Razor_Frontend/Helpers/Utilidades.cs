using System.Globalization;
using System.Text.RegularExpressions;

namespace RssAgregator.Web.Helpers;

/// <summary>
/// Funciones de apoyo para las vistas: formato de fechas y limpieza del HTML de los RSS.
/// </summary>
public static partial class Utilidades
{
    private static readonly CultureInfo Espanol = new("es-DO");

    /// <summary>Formato de fecha en español: «12 de marzo de 2026, 08:30».</summary>
    public static string Fecha(DateTime fecha)
    {
        fecha = FechaLocal(fecha);
        return fecha.ToString("d 'de' MMMM 'de' yyyy, HH:mm", Espanol);
    }

    public static DateTime FechaLocal(DateTime fecha) =>
        fecha.Kind == DateTimeKind.Utc ? fecha.ToLocalTime() : fecha;

    /// <summary>Devuelve la URL de la primera imagen HTTP(S) de un HTML, o null.</summary>
    public static string? ExtraerImagen(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return null;

        var coincidencia = ImagenSrc().Match(html);
        if (!coincidencia.Success) return null;

        var url = System.Net.WebUtility.HtmlDecode(coincidencia.Groups[1].Value).Trim();
        return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            ? url
            : null;
    }

    /// <summary>Tiempo transcurrido en español o la fecha completa si es antiguo.</summary>
    public static string TiempoRelativo(DateTime fecha)
    {
        var utc = fecha.Kind == DateTimeKind.Local ? fecha.ToUniversalTime() : fecha;
        var diferencia = DateTime.UtcNow - utc;

        if (diferencia.TotalMinutes < 1) return "ahora";
        if (diferencia.TotalMinutes < 60) return $"hace {(int)diferencia.TotalMinutes} min";
        if (diferencia.TotalHours < 24) return $"hace {(int)diferencia.TotalHours} h";
        if (diferencia.TotalDays < 2) return "ayer";
        if (diferencia.TotalDays < 7) return $"hace {(int)diferencia.TotalDays} días";
        return Fecha(fecha);
    }

    /// <summary>
    /// Limpieza básica del HTML que viene en la descripción de un RSS (es contenido de terceros):
    /// quita scripts, estilos, iframes, atributos onXXX y enlaces javascript:, y abre los enlaces
    /// en una pestaña nueva. Para producción se recomienda un sanitizador dedicado (HtmlSanitizer).
    /// </summary>
    public static string LimpiarHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return "";

        html = BloquesPeligrosos().Replace(html, "");
        html = AtributosEvento().Replace(html, "");
        html = EnlacesJavascript().Replace(html, "href=\"#\"");
        html = EtiquetaAncla().Replace(html, "<a target=\"_blank\" rel=\"noopener noreferrer\" ");
        return html;
    }

    [GeneratedRegex(@"<(script|style|iframe|object|embed)\b[^>]*>.*?</\1\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex BloquesPeligrosos();

    [GeneratedRegex(@"\son\w+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", RegexOptions.IgnoreCase)]
    private static partial Regex AtributosEvento();

    [GeneratedRegex(@"href\s*=\s*(""\s*javascript:[^""]*""|'\s*javascript:[^']*')", RegexOptions.IgnoreCase)]
    private static partial Regex EnlacesJavascript();

    [GeneratedRegex(@"<a\s", RegexOptions.IgnoreCase)]
    private static partial Regex EtiquetaAncla();

    [GeneratedRegex(@"<img\b[^>]*?\bsrc\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase)]
    private static partial Regex ImagenSrc();
}
