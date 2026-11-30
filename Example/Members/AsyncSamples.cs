namespace Example.Members;

/// <summary>
/// Async shapes: <c>Task</c>, <c>Task&lt;T&gt;</c>, <c>ValueTask</c>, <c>ValueTask&lt;T&gt;</c> and <c>async void</c>.
/// </summary>
public class AsyncSamples
{
    public async Task PingAsync()
    {
        await Task.Delay(1);
    }

    public async Task<int> LoadAsync(int id)
    {
        await Task.Delay(1);

        return id;
    }

    public async ValueTask FlushAsync()
    {
        await Task.Delay(1);
    }

    public async ValueTask<string> ReadAsync(string key)
    {
        await Task.Delay(1);

        return key;
    }

    /// <summary>
    /// <c>async void</c>: the method is marked as asynchronous but never as <c>---@nodiscard</c>.
    /// </summary>
    public async void FireAndForget()
    {
        await Task.Delay(1);
    }

    /// <summary>
    /// Not <c>async</c> but returns <c>ValueTask&lt;T&gt;</c>: the return type alone marks it as asynchronous.
    /// </summary>
    public ValueTask<int> TryReadCount()
    {
        return new ValueTask<int>(0);
    }
}
