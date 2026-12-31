using Azure.Messaging.ServiceBus;
using EmployeeOnboarding.Api.Models;

namespace EmployeeOnboarding.Api.Services;

public class EmployeeMessagePublisher
{
    private readonly ServiceBusSender _sender;

    public EmployeeMessagePublisher(ServiceBusSender sender)
    {
        _sender = sender;
    }

    public async Task PublishEmployeeAsync(Employee employee)
    {
        // Convert employee object into JSON message
        var messageBody = BinaryData.FromObjectAsJson(employee);

        // Create Service Bus message
        var message = new ServiceBusMessage(messageBody)
        {
            ContentType = "application/json",
            Subject = "EmployeeCreated",
            MessageId = employee.EmployeeId
        };

        // Send message to Azure Service Bus topic
        await _sender.SendMessageAsync(message);
    }
}