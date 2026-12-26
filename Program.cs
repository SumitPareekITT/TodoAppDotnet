ITodoService service = new TodoService();
await service.LoadAsync();

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("===== TODO MENU =====");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. List all");
    Console.WriteLine("3. List pending");
    Console.WriteLine("4. List completed");
    Console.WriteLine("5. Search by title");
    Console.WriteLine("6. List sorted by title");
    Console.WriteLine("7. Mark task done");
    Console.WriteLine("8. Delete task");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Title: ");
            string? title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Title cannot be empty.");
                break;
            }
            service.Add(title);
            await service.SaveAsync();
            Console.WriteLine("Task added.");
            break;

        case "2":
            PrintTasks(service.GetAll());
            break;

        case "3":
            PrintTasks(service.GetPending());
            break;

        case "4":
            PrintTasks(service.GetCompleted());
            break;

        case "5":
            Console.Write("Search text: ");
            string? text = Console.ReadLine() ?? "";
            PrintTasks(service.SearchByTitle(text));
            break;

        case "6":
            PrintTasks(service.GetSortedByTitle());
            break;

        case "7":
            Console.Write("Task id: ");
            if (int.TryParse(Console.ReadLine(), out int doneId))
            {
                if (service.MarkDone(doneId))
                {
                    await service.SaveAsync();
                    Console.WriteLine("Marked as done.");
                }
                else Console.WriteLine("Task not found.");
            }
            else Console.WriteLine("Please enter a valid number.");
            break;

        case "8":
            Console.Write("Task id: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
            {
                if (service.Delete(deleteId))
                {
                    await service.SaveAsync();
                    Console.WriteLine("Deleted.");
                }
                else Console.WriteLine("Task not found.");
            }
            else Console.WriteLine("Please enter a valid number.");
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

static void PrintTasks(List<TodoItem> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    foreach (var t in tasks)
    {
        string status = t.IsDone ? "[x]" : "[ ]";
        Console.WriteLine($"{t.Id}. {status} {t.Title}");
    }
}