using System.Text.Json;
using Library.Common.Models;

namespace Library.Common.Services;

public class InMemoryCrudService<T> : ICrudService<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _storage = new();

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        if (!_storage.TryAdd(element.Id, element))
        {
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
        }
    }

    public T Read(Guid id)
    {
        if (_storage.TryGetValue(id, out var element))
        {
            return element;
        }

        throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public IEnumerable<T> ReadAll()
    {
        return _storage.Values.ToList();
    }

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }

        _storage[element.Id] = element;
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.Remove(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }
    }

    public void Save(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(_storage.Values.ToList(), new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(filePath, json);
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл для завантаження не знайдено.", filePath);
        }

        var json = File.ReadAllText(filePath);
        var items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        _storage.Clear();

        foreach (var item in items)
        {
            _storage[item.Id] = item;
        }
    }
}
