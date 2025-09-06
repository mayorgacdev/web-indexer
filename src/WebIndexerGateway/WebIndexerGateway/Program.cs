using Microsoft.AspNetCore.HttpOverrides;
using Yarp.ReverseProxy.Forwarder;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHealthChecks();

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseCors();

// Health check endpoint
app.MapHealthChecks("/health");

// Gateway info endpoint
app.MapGet("/", () => new
{
    Service = "WebIndexer Gateway",
    Version = "1.0.0",
    Status = "Running",
    Timestamp = DateTime.UtcNow,
    Endpoints = new
    {
        Search = "/api/search",
        Websites = "/websites",
        Health = "/health"
    },
    Services = new
    {
        SearchService = "http://localhost:5062",
        WebsitesService = "http://localhost:5237"
    }
});

// Configure reverse proxy with enhanced logging and error handling
app.MapReverseProxy(proxyPipeline =>
{
    proxyPipeline.Use(async (context, next) =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        var startTime = DateTime.UtcNow;
        
        logger.LogInformation("Gateway: {Method} {Path} - Starting request", 
            context.Request.Method, 
            context.Request.Path);

        try
        {
            await next();
            
            var duration = DateTime.UtcNow - startTime;
            logger.LogInformation("Gateway: {Method} {Path} - Completed in {Duration}ms with status {StatusCode}", 
                context.Request.Method, 
                context.Request.Path,
                duration.TotalMilliseconds,
                context.Response.StatusCode);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            logger.LogError(ex, "Gateway: {Method} {Path} - Failed after {Duration}ms", 
                context.Request.Method, 
                context.Request.Path,
                duration.TotalMilliseconds);
            
            context.Response.StatusCode = 502;
            await context.Response.WriteAsync("Bad Gateway - Service unavailable");
        }
    });
});

app.Run();
