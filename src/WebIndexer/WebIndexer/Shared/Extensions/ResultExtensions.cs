using Ardalis.Result;
using WebIndexer.Shared.Models;

namespace WebIndexer.Shared.Extensions;

/// <summary>
/// Extension methods for Ardalis.Result to convert to API responses
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Converts a Result to an ApiResponse
    /// </summary>
    public static ApiResponse ToApiResponse(this Result result)
    {
        return result.IsSuccess
            ? ApiResponse.Success(result.SuccessMessage)
            : ApiResponse.Failure(result.ToErrorList());
    }

    /// <summary>
    /// Converts a Result<T> to an ApiResponse<T>
    /// </summary>
    public static ApiResponse<T> ToApiResponse<T>(this Result<T> result)
    {
        return result.IsSuccess
            ? ApiResponse<T>.Success(result.Value, result.SuccessMessage)
            : ApiResponse<T>.Failure(result.ToErrorList());
    }

    /// <summary>
    /// Converts validation errors to a standardized error list
    /// </summary>
    public static List<string> ToErrorList(this Result result)
    {
        var errors = new List<string>();

        if (result.Errors.Any())
            errors.AddRange(result.Errors);

        if (result.ValidationErrors.Any())
            errors.AddRange(result.ValidationErrors.Select(v => v.ErrorMessage));

        return errors;
    }

    /// <summary>
    /// Converts validation errors to a standardized error list for Result<T>
    /// </summary>
    public static List<string> ToErrorList<T>(this Result<T> result)
    {
        var errors = new List<string>();

        if (result.Errors.Any())
            errors.AddRange(result.Errors);

        if (result.ValidationErrors.Any())
            errors.AddRange(result.ValidationErrors.Select(v => v.ErrorMessage));

        return errors;
    }

    /// <summary>
    /// Creates a failure result with a single error message
    /// </summary>
    public static Result<T> Failure<T>(string errorMessage)
    {
        return Result<T>.Error(errorMessage);
    }

    /// <summary>
    /// Creates a failure result with multiple error messages
    /// </summary>
    public static Result<T> Failure<T>(IEnumerable<string> errorMessages)
    {
        return Result<T>.Error(string.Join("; ", errorMessages));
    }
}
