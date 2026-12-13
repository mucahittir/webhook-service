using Webhooks.Infrastructure;
using Webhooks.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<DeliveryWorker>();

var host = builder.Build();
host.Run();
