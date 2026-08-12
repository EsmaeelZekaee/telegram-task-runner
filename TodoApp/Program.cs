using TodoApp.Services;

var todoService = new TodoService();
var exitRequested = false;

while (!exitRequested)
{
    ShowMenu();
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddTodo(todoService);
            break;
        case "2":
            ListTodos(todoService);
            break;
        case "3":
            CompleteTodo(todoService);
            break;
        case "4":
            DeleteTodo(todoService);
            break;
        case "5":
            exitRequested = true;
            break;
        default:
            Console.WriteLine("Invalid option. Please select a number from 1 to 5.");
            break;
    }

    Console.WriteLine();
}

static void ShowMenu()
{
    Console.WriteLine("===== TODO APP =====");
    Console.WriteLine();
    Console.WriteLine("1. Add Todo");
    Console.WriteLine("2. List Todos");
    Console.WriteLine("3. Complete Todo");
    Console.WriteLine("4. Delete Todo");
    Console.WriteLine("5. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");
}

static void AddTodo(TodoService service)
{
    Console.Write("Enter the todo title: ");
    var title = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("Todo title cannot be empty.");
        return;
    }

    var todo = service.AddTodo(title);
    Console.WriteLine($"Todo added with ID {todo.Id}.");
}

static void ListTodos(TodoService service)
{
    var todos = service.GetAll();

    if (todos.Count == 0)
    {
        Console.WriteLine("No todos yet.");
        return;
    }

    foreach (var todo in todos)
    {
        var status = todo.IsCompleted ? "[x]" : "[ ]";
        Console.WriteLine($"{status} {todo.Id}. {todo.Title}");
    }
}

static void CompleteTodo(TodoService service)
{
    Console.Write("Enter the ID of the todo to complete: ");

    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    if (!service.CompleteTodo(id))
    {
        Console.WriteLine($"No todo found with ID {id}.");
        return;
    }

    Console.WriteLine($"Todo {id} marked as completed.");
}

static void DeleteTodo(TodoService service)
{
    Console.Write("Enter the ID of the todo to delete: ");

    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    if (!service.DeleteTodo(id))
    {
        Console.WriteLine($"No todo found with ID {id}.");
        return;
    }

    Console.WriteLine($"Todo {id} deleted.");
}
