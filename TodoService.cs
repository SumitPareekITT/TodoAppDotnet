using System.Text.Json;

public class TodoService : ITodoService
{
    private readonly string _filePath;
    private List<TodoItem> todos = new();

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public TodoService(string filePath = "todos.json")
    {
        _filePath = filePath;
    }

    public async Task LoadAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine("No saved file found");
                return;
            }

            string json = await File.ReadAllTextAsync(_filePath);
            var items = JsonSerializer.Deserialize<List<TodoItem>>(json);
            todos = items ?? new List<TodoItem>();
        }
        catch (JsonException)
        {
            Console.WriteLine("Error. Starting with an empty list.");
            todos = new List<TodoItem>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not read file: {ex.Message}");
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            string json = JsonSerializer.Serialize(todos, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not save file: {ex.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("No permission to write the file.");
        }
    }

    public TodoItem Add(string title)
    {
        int nextId = todos.Count == 0 ? 1 : todos.Max(t => t.Id) + 1;
        var item = new TodoItem { Id = nextId, Title = title, IsDone = false };
        todos.Add(item);
        return item;
    }

    public bool MarkDone(int id)
    {
        var item = todos.FirstOrDefault(t => t.Id == id);
        if (item == null) return false;

        item.IsDone = true;
        return true;
    }

    public bool Delete(int id)
    {
        var item = todos.FirstOrDefault(t => t.Id == id);
        if (item == null) return false;

        todos.Remove(item);
        return true;
    }

    public List<TodoItem> GetAll() => todos.ToList();

    public List<TodoItem> GetPending() =>
        todos.Where(t => !t.IsDone).ToList();

    public List<TodoItem> GetCompleted() =>
        todos.Where(t => t.IsDone).ToList();

    public List<TodoItem> SearchByTitle(string text) =>
        todos.Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
              .ToList();

    public List<TodoItem> GetSortedByTitle() =>
        todos.OrderBy(t => t.Title).ToList();
}