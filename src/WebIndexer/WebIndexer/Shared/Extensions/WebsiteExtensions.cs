using SharedKernel.IntegrationEvents.WebIndexer;
using System;
using WebIndexer.Features.Websites;
using WebIndexer.Shared.Domain;
using WebIndexer.Shared.Models;

namespace WebIndexer.Shared.Extensions;

public static class WebsiteExtensions
{
    public static WebsiteCreated ToWebsiteIntegrationEvent(this Website createdWebsite)
    {
        return new WebsiteCreated(
            createdWebsite.Id,
            createdWebsite.Url,
            createdWebsite.Title,
            createdWebsite.Description,
            createdWebsite.FaviconUrl,
            createdWebsite.PageCount,
            createdWebsite.CreatedAt,
            createdWebsite.CreatedBy);
    }

    public static WebsiteInfo ToWebsiteInfo(this Website website)
    {
        return new WebsiteInfo(
            website.Url,
            website.Title,
            website.Description,
            website.FaviconUrl,
            website.PageCount,
            website.Id);
    }
}
