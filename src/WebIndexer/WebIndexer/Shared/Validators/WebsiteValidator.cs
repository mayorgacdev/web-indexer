using FluentValidation;
using WebIndexer.Shared.Domain;
using WebIndexer.Shared.Repositories;

namespace WebIndexer.Shared.Validators;

public class WebsiteValidator : AbstractValidator<Website>
{
    private readonly IStore<Website> _repository;

    public WebsiteValidator(IStore<Website> repository)
    {
        _repository = repository;

        RuleFor(website => website.Url)
            .NotEmpty()
            .WithMessage("URL is required")
            .MaximumLength(2048)
            .WithMessage("URL cannot exceed 2048 characters")
            .MustAsync(BeUniqueUrlAsync)
            .WithMessage("A website with this URL already exists");

        RuleFor(website => website.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(500)
            .WithMessage("Title cannot exceed 500 characters");

        RuleFor(website => website.Description)
            .NotEmpty()
            .WithMessage("Description is required")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters");

        RuleFor(website => website.FaviconUrl)
            .NotEmpty()
            .WithMessage("Favicon URL is required");

        RuleFor(website => website.PageCount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Page count must be greater than or equal to 0");
    }

    private async Task<bool> BeUniqueUrlAsync(string url, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(url))
            return false;

        var existingWebsite = await _repository.FirstOrDefaultAsync(w => w.Url == url && !w.IsDeleted, cancellationToken);
        
        return existingWebsite is null;
    }
}
