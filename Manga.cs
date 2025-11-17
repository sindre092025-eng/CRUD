public class Manga
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Volume { get; set; }
    public string Released { get; set; } = "";
}