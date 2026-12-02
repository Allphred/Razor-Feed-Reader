namespace RssAgregator.Web.Models;

/// <summary>
/// Cuerpo de PATCH /api/articles/{id}. Solo se envían los campos con valor
/// (los nulos se omiten al serializar), igual que ArticlePatchDto en la API.
/// </summary>
public class ArticuloPatch
{
    public bool? IsRead { get; set; }
    public bool? IsSaved { get; set; }
    public bool? IsDiscarded { get; set; }
}
