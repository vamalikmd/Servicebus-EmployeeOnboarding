using Azure.Messaging.ServiceBus;
using EmployeeOnboarding.Worker;

var builder = Host.CreateApplicationBuilder(args);

var connectionString =
    builder.Configuration["ServiceBus:ConnectionString"]
    ?? throw new InvalidOperationException(
        "Service Bus connection string is missing.");

builder.Services.AddSingleton(
    new ServiceBusClient(connectionString));

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();