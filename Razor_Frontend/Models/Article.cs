namespace RssAgregator.Web.Models;

/// <summary>
/// Artículo devuelto por GET /api/articles. Incluye su fuente (Feed) cuando la API la envía.
/// </summary>
public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Link { get; set; } = "";
    public string? Description { get; set; }
    public DateTime PublishedDate { get; set; }
    public bool IsRead { get; set; }
    public bool IsSaved { get; set; }
    public bool IsDiscarded { get; set; }
    public int FeedId { get; set; }
    public Feed? Feed { get; set; }
}
