using CurrencyUpdater;
using Microsoft.Extensions.Http.Resilience;
using CurrencyUpdater.Options;
using CurrencyUpdater.Services;

System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is required.");

builder.Services.Configure<CbrOptions>(builder.Configuration.GetSection(CbrOptions.SectionName));
builder.Services.AddHttpClient("cbr")
    .AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 3;
        options.Retry.Delay = TimeSpan.FromSeconds(2);
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
        options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(2);
    });

builder.Services.AddSingleton(new CurrencyRepository(connectionString));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
