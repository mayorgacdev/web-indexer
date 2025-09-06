using FluentValidation;

namespace WebIndexer.Shared.Models.Requests;

/// <summary>
/// Validator for CreateWebsiteRequest
/// </summary>
public class CreateWebsiteRequestValidator : AbstractValidator<CreateWebsiteRequest>
{
    public CreateWebsiteRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .WithMessage("URL is required")
            .MaximumLength(2048)
            .WithMessage("URL cannot exceed 2048 characters")
            .Must(BeValidUrl)
            .WithMessage("URL must be a valid URL format");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(500)
            .WithMessage("Title cannot exceed 500 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters");

        RuleFor(x => x.FaviconUrl)
            .NotEmpty()
            .WithMessage("Favicon URL is required")
            .Must(BeValidUrl)
            .WithMessage("Favicon URL must be a valid URL format");
    }

    private static bool BeValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}
