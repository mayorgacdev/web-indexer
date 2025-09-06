namespace WebIndexer.Shared.Models;

public record ApiResponse<T>
{
    public bool IsSuccess { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public List<string> Errors { get; init; } = new();
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse<T> Success(T data, string? message = null)
        => new() { IsSuccess = true, Data = data, Message = message };

    public static ApiResponse<T> Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors ?? new() };

    public static ApiResponse<T> Failure(List<string> errors)
        => new() { IsSuccess = false, Errors = errors };
}

public record ApiResponse
{
    public bool IsSuccess { get; init; }
    public string? Message { get; init; }
    public List<string> Errors { get; init; } = new();
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static ApiResponse Success(string? message = null)
        => new() { IsSuccess = true, Message = message };

    public static ApiResponse Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors ?? new() };

    public static ApiResponse Failure(List<string> errors)
        => new() { IsSuccess = false, Errors = errors };
}
