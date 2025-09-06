using WebIndexer.Shared.Slices;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddWebIndexerServices(builder.Configuration)
    .AddWebIndexerInfrastructure(builder.Configuration)
    .AddWebIndexerApplication(builder.Configuration);

var app = builder.Build();

app.ConfigureWebIndexerPipeline();

app.Run();