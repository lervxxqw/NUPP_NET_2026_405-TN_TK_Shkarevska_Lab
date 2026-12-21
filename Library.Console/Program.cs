using Library.Common.Models;
using Library.Common.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataDirectory);
var booksFile = Path.Combine(dataDirectory, "books.json");

var books = new ThreadSafeCrudServiceAsync<Book>(booksFile);

Console.WriteLine("=== Лабораторна робота №2. Багатопотоковість, LINQ, пагінація ===");
Console.WriteLine("Паралельне створення 1000 книг через Parallel.For...");

Parallel.For(0, 1000, _ =>
{
    var book = Book.CreateNew();
    books.CreateAsync(book).GetAwaiter().GetResult();
});

var allBooks = (await books.ReadAllAsync()).ToList();
Console.WriteLine($"Створено книг: {allBooks.Count}");
Console.WriteLine();

PrintNumericStats("Ціна", allBooks.Select(book => (double)book.Price));
PrintNumericStats("Кількість сторінок", allBooks.Select(book => (double)book.PageCount));
PrintNumericStats("Рік видання", allBooks.Select(book => (double)book.PublicationYear));
PrintNumericStats("Доступні примірники", allBooks.Select(book => (double)book.AvailableCopies));

var firstPage = (await books.ReadAllAsync(1, 5)).ToList();
Console.WriteLine("Перша сторінка (5 книг):");
foreach (var book in firstPage)
{
    Console.WriteLine($"- {book.GetShortInfo()}");
}

Console.WriteLine();
await books.SaveAsync();
Console.WriteLine($"Колекцію збережено у файл: {booksFile}");

var restored = new ThreadSafeCrudServiceAsync<Book>(booksFile);
await restored.LoadAsync();
Console.WriteLine($"Після завантаження з файлу книг: {restored.Count()}");
Console.WriteLine();

await DemonstrateSynchronizationPrimitivesAsync();

static void PrintNumericStats(string title, IEnumerable<double> values)
{
    var list = values.ToList();
    Console.WriteLine($"{title}: min={list.Min():0.##}, max={list.Max():0.##}, avg={list.Average():0.##}");
}

static async Task DemonstrateSynchronizationPrimitivesAsync()
{
    Console.WriteLine("=== Примітиви синхронізації ===");

    var lockCounter = 0;
    var locker = new object();
    Parallel.For(0, 1000, _ =>
    {
        lock (locker)
        {
            lockCounter++;
        }
    });
    Console.WriteLine($"lock: лічильник після 1000 паралельних збільшень = {lockCounter}");

    var semaphore = new SemaphoreSlim(3, 3);
    var concurrentWorkers = 0;
    var maxObserved = 0;
    var tasks = Enumerable.Range(0, 12).Select(async index =>
    {
        await semaphore.WaitAsync();
        try
        {
            var current = Interlocked.Increment(ref concurrentWorkers);
            Interlocked.Exchange(ref maxObserved, Math.Max(Volatile.Read(ref maxObserved), current));
            await Task.Delay(30);
            Interlocked.Decrement(ref concurrentWorkers);
        }
        finally
        {
            semaphore.Release();
        }
    });
    await Task.WhenAll(tasks);
    Console.WriteLine($"SemaphoreSlim: максимум одночасних задач = {maxObserved} (ліміт 3)");

    using var autoResetEvent = new AutoResetEvent(false);
    var signalReceived = false;
    var waiter = Task.Run(() =>
    {
        signalReceived = autoResetEvent.WaitOne(TimeSpan.FromSeconds(2));
    });
    await Task.Delay(50);
    autoResetEvent.Set();
    await waiter;
    Console.WriteLine($"AutoResetEvent: сигнал отримано = {signalReceived}");
}
