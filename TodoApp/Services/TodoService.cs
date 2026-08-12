using TodoApp.Models;

namespace TodoApp.Services;

public class TodoService
{
    private readonly List<TodoItem> _todos = [];

    private int _nextId = 1;

    public IReadOnlyList<TodoItem> GetAll() => _todos;

    public TodoItem AddTodo(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Todo title cannot be empty.", nameof(title));
        }

        var todo = new TodoItem
        {
            Id = _nextId++,
            Title = title.Trim(),
            IsCompleted = false,
        };

        _todos.Add(todo);
        return todo;
    }

    public bool CompleteTodo(int id)
    {
        var todo = FindTodo(id);
        if (todo is null)
        {
            return false;
        }

        todo.IsCompleted = true;
        return true;
    }

    public bool DeleteTodo(int id)
    {
        var todo = FindTodo(id);
        return todo is not null && _todos.Remove(todo);
    }

    private TodoItem? FindTodo(int id) => _todos.FirstOrDefault(t => t.Id == id);
}
