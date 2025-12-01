namespace UrlShortener.Data;

public class UrlMapping
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string OriginalUrl { get; set; } = "";
}
