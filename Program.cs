
class Program
{
    static void Main()
    {
        var repo = new GenericCsvRepository<Manga>(
            filePath: @"C:\Users\Instruktor\Documents\Manga_Data\Manga.csv",
            header: "Id,Title,Author,Volume,Released",
            fromCols: cols => new Manga {
                Id = Guid.TryParse(cols.ElementAtOrDefault(0), out var g) ? g : Guid.NewGuid(),
                Title = cols.ElementAtOrDefault(1) ?? "",
                Author = cols.ElementAtOrDefault(2) ?? "",
                Volume = int.TryParse(cols.ElementAtOrDefault(3), out var v) ? v : 0,
                Released = cols.ElementAtOrDefault(4) ?? ""
            },
            toCols: m => new[] { m.Id.ToString(), m.Title, m.Author, m.Volume.ToString(), m.Released }
        );

        var newM = new Manga { Title = "Vinland Saga", Author = "Makoto Yukimura", Volume = 1, Released = "2005" };
        repo.Add(newM);

        var all = repo.GetAll().ToList();
        Console.WriteLine($"Total rows: {all.Count}");

        bool removed = repo.Delete(newM.Id);
        Console.WriteLine(removed ? "Deleted" : "Not found");
    }
}