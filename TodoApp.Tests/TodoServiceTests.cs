using TodoApp.Services;

namespace TodoApp.Tests;

public class TodoServiceTests
{
    [Fact]
    public void AddTodo_AddsTodoWithUniqueId()
    {
        var service = new TodoService();

        var first = service.AddTodo("Buy milk");
        var second = service.AddTodo("Write code");

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal("Buy milk", first.Title);
        Assert.False(first.IsCompleted);
    }

    [Fact]
    public void GetAll_ReturnsAllAddedTodos()
    {
        var service = new TodoService();
        service.AddTodo("Buy milk");
        service.AddTodo("Write code");

        var todos = service.GetAll();

        Assert.Equal(2, todos.Count);
    }

    [Fact]
    public void GetAll_ReturnsEmptyListWhenNoTodos()
    {
        var service = new TodoService();

        var todos = service.GetAll();

        Assert.Empty(todos);
    }

    [Fact]
    public void CompleteTodo_MarksTodoAsCompleted()
    {
        var service = new TodoService();
        var todo = service.AddTodo("Buy milk");

        var result = service.CompleteTodo(todo.Id);

        Assert.True(result);
        Assert.True(todo.IsCompleted);
    }

    [Fact]
    public void CompleteTodo_NonExistingTodo_ReturnsFalse()
    {
        var service = new TodoService();

        var result = service.CompleteTodo(999);

        Assert.False(result);
    }

    [Fact]
    public void DeleteTodo_RemovesTodoFromList()
    {
        var service = new TodoService();
        var todo = service.AddTodo("Buy milk");

        var result = service.DeleteTodo(todo.Id);

        Assert.True(result);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void DeleteTodo_NonExistingTodo_ReturnsFalse()
    {
        var service = new TodoService();

        var result = service.DeleteTodo(999);

        Assert.False(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AddTodo_InvalidTitle_ThrowsArgumentException(string? title)
    {
        var service = new TodoService();

        Assert.Throws<ArgumentException>(() => service.AddTodo(title!));
    }

    [Fact]
    public void AddTodo_TrimsTitle()
    {
        var service = new TodoService();

        var todo = service.AddTodo("  Buy milk  ");

        Assert.Equal("Buy milk", todo.Title);
    }
}
