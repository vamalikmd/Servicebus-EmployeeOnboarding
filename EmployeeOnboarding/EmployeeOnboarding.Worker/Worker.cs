using Azure.Messaging.ServiceBus;
using EmployeeOnboarding.Worker.Models;
using System.Text.Json;

namespace EmployeeOnboarding.Worker;

public class Worker : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    private ServiceBusProcessor? _processor;

    public Worker(
        ServiceBusClient client,
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _client = client;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var topicName =
            _configuration["ServiceBus:TopicName"]!;

        var subscriptionName =
            _configuration["ServiceBus:SubscriptionName"]!;

        _processor = _client.CreateProcessor(
            topicName,
            subscriptionName,
            new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1
            });

        _processor.ProcessMessageAsync += ProcessMessageAsync;
        _processor.ProcessErrorAsync += ProcessErrorAsync;

        _logger.LogInformation(
            "Listening to subscription: {Subscription}",
            subscriptionName);

        await _processor.StartProcessingAsync(stoppingToken);

        // Keep the worker running until shutdown.
        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            var employee =
                args.Message.Body.ToObjectFromJson<Employee>();

            if (employee == null ||
                string.IsNullOrWhiteSpace(employee.EmployeeId))
            {
                await args.DeadLetterMessageAsync(
                    args.Message,
                    "InvalidEmployee",
                    "Employee details are missing.");

                return;
            }

            _logger.LogInformation(
                "Employee received: {EmployeeId}",
                employee.EmployeeId);

            Console.WriteLine("--------------------------------");
            Console.WriteLine("EMPLOYEE MESSAGE RECEIVED");
            Console.WriteLine($"ID: {employee.EmployeeId}");
            Console.WriteLine($"Name: {employee.Name}");
            Console.WriteLine($"Department: {employee.Department}");
            Console.WriteLine($"Email: {employee.Email}");
            Console.WriteLine("--------------------------------");

            // Acknowledge successful processing.
            await args.CompleteMessageAsync(args.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing employee message.");

            await args.AbandonMessageAsync(args.Message);
        }
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(
            args.Exception,
            "Service Bus processing error. Entity: {Entity}",
            args.EntityPath);

        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor != null)
        {
            await _processor.StopProcessingAsync(cancellationToken);

            await _processor.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}