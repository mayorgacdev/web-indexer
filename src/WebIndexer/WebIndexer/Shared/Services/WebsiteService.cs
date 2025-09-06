using Ardalis.Result;
using FluentValidation;
using MassTransit;
using WebIndexer.Shared.Domain;
using WebIndexer.Shared.Extensions;
using WebIndexer.Shared.Models;
using WebIndexer.Shared.Repositories;

namespace WebIndexer.Shared.Services;

public interface IWebsiteService
{
    Task<Result<WebsiteInfo>> CreateWebsiteAsync(Website website);
}

public class WebsiteService(IStore<Website> repository, IPublishEndpoint publishEndpoint, IValidator<Website> validator) : IWebsiteService
{
    public async Task<Result<WebsiteInfo>> CreateWebsiteAsync(Website website)
    {
        var validationResult = await validator.ValidateAsync(website);
        if (!validationResult.IsValid)
        {
            return Result<WebsiteInfo>.Invalid([.. validationResult.Errors.Select(e => new ValidationError(e.ErrorMessage))]);
        }

        var createdWebsite = await repository.AddAsync(website);
        await publishEndpoint.Publish(createdWebsite.ToWebsiteIntegrationEvent());

        var result = await repository.SaveChangesAsync(CancellationToken.None);
        return Result<WebsiteInfo>.Success(createdWebsite.ToWebsiteInfo());
    }
}