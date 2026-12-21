using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;
using Library.Common.Models;

namespace Library.Common.Services;

public class ThreadSafeCrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _storage = new();
    private readonly SemaphoreSlim _fileSemaphore = new(1, 1);
    private readonly object _syncRoot = new();
    private readonly string _filePath;

    public ThreadSafeCrudServiceAsync(string filePath)
    {
        _filePath = filePath;
    }

    public Task CreateAsync(T element)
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

        return Task.CompletedTask;
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (_storage.TryGetValue(id, out var element))
        {
            return Task.FromResult(element);
        }

        throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> snapshot;
        lock (_syncRoot)
        {
            snapshot = _storage.Values.ToList();
        }

        return Task.FromResult(snapshot);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки має бути більшим за 0.");
        }

        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Розмір сторінки має бути більшим за 0.");
        }

        IEnumerable<T> pageItems;
        lock (_syncRoot)
        {
            pageItems = _storage.Values
                .OrderBy(item => item.Id)
                .Skip((page - 1) * amount)
                .Take(amount)
                .ToList();
        }

        return Task.FromResult(pageItems);
    }

    public Task UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }

        _storage[element.Id] = element;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.TryRemove(element.Id, out _))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }

        return Task.CompletedTask;
    }

    public async Task SaveAsync()
    {
        await _fileSemaphore.WaitAsync();
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            List<T> snapshot;
            lock (_syncRoot)
            {
                snapshot = _storage.Values.ToList();
            }

            var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    public async Task LoadAsync()
    {
        await _fileSemaphore.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException("Файл для завантаження не знайдено.", _filePath);
            }

            var json = await File.ReadAllTextAsync(_filePath);
            var items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();

            lock (_syncRoot)
            {
                _storage.Clear();
                foreach (var item in items)
                {
                    _storage[item.Id] = item;
                }
            }
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        List<T> snapshot;
        lock (_syncRoot)
        {
            snapshot = _storage.Values.ToList();
        }

        return snapshot.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
