using Azure.Messaging.ServiceBus;
using EmployeeOnboarding.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var serviceBusConnection =
    builder.Configuration["ServiceBus:ConnectionString"]
    ?? throw new InvalidOperationException(
        "Service Bus connection string is missing.");

var topicName =
    builder.Configuration["ServiceBus:TopicName"]
    ?? throw new InvalidOperationException(
        "Service Bus topic name is missing.");

// Register Service Bus client
builder.Services.AddSingleton(
    new ServiceBusClient(serviceBusConnection));

// Register topic sender
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<ServiceBusClient>()
      .CreateSender(topicName));

// Register our publisher service
builder.Services.AddScoped<EmployeeMessagePublisher>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
