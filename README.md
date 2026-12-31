# Azure Service Bus & Logic Apps | Publish-Subscribe Pattern with .NET

In this video, we explore how to build an event-driven integration architecture using **Microsoft Azure Service Bus, Azure Logic Apps and .NET**.

We'll use a practical Employee Onboarding example to understand how multiple applications can communicate asynchronously using the Publish/Subscribe messaging pattern.

### Architecture covered

1. **.NET Web API (Publisher)** – Receives employee details and publishes an event.
2. **Azure Service Bus Topic** – Receives and distributes messages to multiple subscriptions.
3. **Azure Logic Apps (Subscriber)** – Triggers workflows to handle integration tasks.
4. **.NET Worker Service (Subscriber)** – Consumes messages and performs background processing.

### Concepts covered
- Azure Service Bus Topics and Subscriptions
- Publish/Subscribe messaging pattern
- Message-based communication
- Asynchronous processing
- Loose coupling between applications
- Multiple independent subscribers
- Logic Apps integration with Service Bus
- .NET Web API integration with Azure Service Bus

### What will you learn?

Understand how a single application can publish an event once and allow multiple independent applications to consume and process that event without being directly dependent on each other.

This is a practical introduction to modern cloud integration and event-driven architecture using Microsoft Azure and .NET.

**Technologies:** C#, ASP.NET Core Web API, .NET Worker Service, Azure Service Bus, Azure Logic Apps.

#Azure #AzureServiceBus #LogicApps #DotNet #CSharp #PublishSubscribe #EventDrivenArchitecture #CloudIntegration #AzureIntegration
