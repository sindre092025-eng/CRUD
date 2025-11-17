public class GenericCsvRepository<T>
{
    private readonly string _filePath;
    private readonly string _header;
    private readonly Func<string[], T> _fromCols;
    private readonly Func<T, string[]> _toCols;

    public GenericCsvRepository(string filePath, string header,
        Func<string[], T> fromCols, Func<T, string[]> toCols)
    {
        _filePath = filePath;
        _header = header;
        _fromCols = fromCols;
        _toCols = toCols;

        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(_filePath))
            File.WriteAllText(_filePath, _header + Environment.NewLine);
    }

    public IEnumerable<T> GetAll()
    {
        var lines = File.ReadAllLines(_filePath);
        if (lines.Length <= 1) return Enumerable.Empty<T>();
        var list = new List<T>();
        for (int i = 1; i < lines.Length; i++)
        {
            var cols = lines[i].Split(',');
            if (cols.Length == 0) continue;
            list.Add(_fromCols(cols));
        }
        return list;
    }

    public T? Get(Guid id) => GetAll().FirstOrDefault(item =>
    {
        var cols = _toCols(item);
        return cols.Length > 0 && Guid.TryParse(cols[0], out var g) && g == id;
    });

    public void Add(T item)
    {
        var cols = _toCols(item);
        File.AppendAllText(_filePath, string.Join(',', cols) + Environment.NewLine);
    }

    public bool Update(Guid id, Action<T> updateAction)
    {
        var lines = File.ReadAllLines(_filePath).ToList();
        if (lines.Count <= 1) return false;
        for (int i = 1; i < lines.Count; i++)
        {
            var cols = lines[i].Split(',');
            if (!Guid.TryParse(cols[0], out var rowId) || rowId != id) continue;
            var item = _fromCols(cols);
            updateAction(item);
            lines[i] = string.Join(',', _toCols(item));
            File.WriteAllLines(_filePath, lines);
            return true;
        }
        return false;
    }

    public bool Delete(Guid id)
    {
        var lines = File.ReadAllLines(_filePath).ToList();
        if (lines.Count <= 1) return false;
        for (int i = 1; i < lines.Count; i++)
        {
            var cols = lines[i].Split(',');
            if (!Guid.TryParse(cols[0], out var rowId)) continue;
            if (rowId == id)
            {
                lines.RemoveAt(i);
                File.WriteAllLines(_filePath, lines);
                return true;
            }
        }
        return false;
    }
}