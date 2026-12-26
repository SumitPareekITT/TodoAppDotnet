public interface ITodoService
{
    // File operations (async)
    Task LoadAsync();
    Task SaveAsync();

    // Basic operations
    TodoItem Add(string title);
    bool MarkDone(int id);
    bool Delete(int id);

    // LINQ-based queries
    List<TodoItem> GetAll();
    List<TodoItem> GetPending();
    List<TodoItem> GetCompleted();
    List<TodoItem> SearchByTitle(string text);
    List<TodoItem> GetSortedByTitle();
}