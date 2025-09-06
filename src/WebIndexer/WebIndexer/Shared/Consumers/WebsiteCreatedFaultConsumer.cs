
using MassTransit;
using SharedKernel.IntegrationEvents.WebIndexer;

namespace WebIndexer.Shared.Consumers;

public class WebsiteCreatedFaultConsumer : IConsumer<Fault<WebsiteCreated>>
{
    private readonly ILogger<WebsiteCreatedFaultConsumer> _logger;

    public WebsiteCreatedFaultConsumer(ILogger<WebsiteCreatedFaultConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<Fault<WebsiteCreated>> context)
    {
        var fault = context.Message;
        var originalMessage = fault.Message;
        var exceptions = fault.Exceptions;

        _logger.LogError(
            "Website creation failed for URL: {Url}. " +
            "Fault occurred at: {Timestamp}. " +
            "Exception details: {ExceptionDetails}",
            originalMessage.Url,
            fault.Timestamp,
            string.Join("; ", exceptions.Select(ex => $"{ex.ExceptionType}: {ex.Message}")));

        foreach (var exception in exceptions)
        {
            _logger.LogError(
                "Fault exception details - Type: {ExceptionType}, Message: {Message}, StackTrace: {StackTrace}",
                exception.ExceptionType,
                exception.Message,
                exception.StackTrace);
        }

        await HandleFaultByType(originalMessage, exceptions, context);

        _logger.LogWarning(
            "Website creation fault processed - URL: {Url}, FaultId: {FaultId}",
            originalMessage.Url,
            context.MessageId);
    }

    private async Task HandleFaultByType(
        WebsiteCreated originalMessage, 
        IEnumerable<ExceptionInfo> exceptions, 
        ConsumeContext<Fault<WebsiteCreated>> context)
    {
        var hasValidationError = exceptions.Any(ex => 
            ex.ExceptionType.Contains("ValidationException") || 
            ex.ExceptionType.Contains("ArgumentException"));

        var hasDatabaseError = exceptions.Any(ex => 
            ex.ExceptionType.Contains("DbUpdateException") || 
            ex.ExceptionType.Contains("SqlException") ||
            ex.ExceptionType.Contains("NpgsqlException"));

        var hasNetworkError = exceptions.Any(ex => 
            ex.ExceptionType.Contains("HttpRequestException") || 
            ex.ExceptionType.Contains("TimeoutException"));

        if (hasValidationError)
        {
            _logger.LogWarning(
                "Website creation failed due to validation error for URL: {Url}. " +
                "This indicates invalid data was provided and should not be retried.",
                originalMessage.Url);

            await HandleValidationFailure(originalMessage, context);
        }
        else if (hasDatabaseError)
        {
            _logger.LogError(
                "Website creation failed due to database error for URL: {Url}. " +
                "This may be a temporary issue and could be retried.",
                originalMessage.Url);
            
            await HandleDatabaseFailure(originalMessage, context);
        }
        else if (hasNetworkError)
        {
            _logger.LogWarning(
                "Website creation failed due to network error for URL: {Url}. " +
                "This is likely a temporary issue and should be retried.",
                originalMessage.Url);
            
            await HandleNetworkFailure(originalMessage, context);
        }
        else
        {
            _logger.LogError(
                "Website creation failed due to unknown error for URL: {Url}. " +
                "Manual investigation required.",
                originalMessage.Url);
            
            await HandleUnknownFailure(originalMessage, context);
        }
    }

    private Task HandleValidationFailure(WebsiteCreated originalMessage, ConsumeContext<Fault<WebsiteCreated>> context)
    {
        _logger.LogInformation(
            "Validation failure for website creation - URL: {Url} will not be retried",
            originalMessage.Url);
        
        return Task.CompletedTask;
    }

    private Task HandleDatabaseFailure(WebsiteCreated originalMessage, ConsumeContext<Fault<WebsiteCreated>> context)
    {
        _logger.LogInformation(
            "Database failure for website creation - URL: {Url} may be retried by MassTransit",
            originalMessage.Url);
        
        return Task.CompletedTask;
    }

    private Task HandleNetworkFailure(WebsiteCreated originalMessage, ConsumeContext<Fault<WebsiteCreated>> context)
    {
        _logger.LogInformation(
            "Network failure for website creation - URL: {Url} will be retried by MassTransit",
            originalMessage.Url);
        
        return Task.CompletedTask;
    }

    private Task HandleUnknownFailure(WebsiteCreated originalMessage, ConsumeContext<Fault<WebsiteCreated>> context)
    {
        _logger.LogCritical(
            "Unknown failure for website creation - URL: {Url} requires manual investigation. " +
            "Consider implementing alerting for this scenario.",
            originalMessage.Url);
        return Task.CompletedTask;
    }
}
