using MassTransit;
using Typesense.Setup;
using WebIndexerSearch.Shared.Consumers;
using WebIndexerSearch.Shared.Extensions;
using WebIndexerSearch.Shared.Services;
using WebIndexerSearch.Shared.Slices;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddLogging();

builder.Services.AddTypesenseClient(config =>
{
    config.ApiKey = builder.Configuration["Typesense:ApiKey"] ?? "mysecretapikey";
    config.Nodes = new List<Node>
    {
        new Node(
            builder.Configuration["Typesense:Host"] ?? "localhost", 
            builder.Configuration["Typesense:Port"] ?? "8108", 
            builder.Configuration["Typesense:Protocol"] ?? "http")
    };
}, enableHttpCompression: false);
builder.Services.AddWebIndexerServices();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumersFromNamespaceContaining<WebsiteCreatedConsumer>();

    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("search", false));

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.UseMessageRetry(r =>
        {
            r.Handle<RabbitMqConnectionException>();
            r.Interval(5, TimeSpan.FromSeconds(10));
        });

        cfg.Host(builder.Configuration["RabbitMq:Host"], "/", h =>
        {
            h.Username(builder.Configuration.GetValue("RabbitMq:Username", "guest"));
            h.Password(builder.Configuration.GetValue("RabbitMq:Password", "guest"));
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

app.ConfigureWebIndexerPipeline();

using (var scope = app.Services.CreateScope())
{
    var searchService = scope.ServiceProvider.GetRequiredService<ISearchService>();
    await searchService.CreateCollectionIfNotExistsAsync();
}

app.Run();
