namespace Library.Common.Services;

public interface ICrudServiceAsync<T> : IEnumerable<T>
{
    Task CreateAsync(T element);
    Task<T> ReadAsync(Guid id);
    Task<IEnumerable<T>> ReadAllAsync();
    Task<IEnumerable<T>> ReadAllAsync(int page, int amount);
    Task UpdateAsync(T element);
    Task RemoveAsync(T element);
    Task SaveAsync();
}
