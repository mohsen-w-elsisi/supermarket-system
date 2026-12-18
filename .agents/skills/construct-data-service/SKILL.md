---
name: construct-data-service
description: This skill describes how to create a data service for the application to connect the UI layer to the data layer. It should be used when the user asks to create a service or connect frontend and backed.
---

# Construct Data Service

## What is a data service?

A data service is a regular C-sharp class under the `SuperMarketSystem.Services` namespace. It provides methods which can be used by Blazor components or API endpoints to access the database. They are usually injected into Blazor components using the `@inject` directive.

An example of a data service is [StaffService](./ExampleService.cs).

## How to configure a service and access its dependancies

To configure a data service, you need to register it in the `program.cs` file using the `AddScoped` method. This ensures that a new instance of the service is created for each request.

```csharp
builder.Services.AddScoped<StaffService>();
```

To access the service's dependencies, you can inject them into the service's constructor. For example, if the service needs to access the database, you can inject the `IDataGateway` interface into the constructor. All services except for those related to customers and executive managers should inheirit from `BaseLocationService` which provides access to the `LocationAuthorisationHandler` and logging.

## How services deal with authentication

Services can utilize the `LocationAuthorisationHandler` to check if the user is authorised to access a particular location. In practice this is done by calling the protected function `AssertAuthorised()` at the beginning of every operation provided by the service.

## Connection to Data Layer

Service classes rely on the Pemtancy injection to access the database resources. They access the database through the `IDataGateway`which is injected into them as shown in the example below.

```csharp
public class StaffService(IDataGateway dataGateway)
{
  private readonly IDataGateway DataGateway = dataGateway;
   // ...
}
```

To enable the dependacny injection, the service must be registered in the `program.cs` file. As shown.

```csharp
builder.Services.AddScoped<StaffService>();
```

## Connection to the UI layer

Data services are injected into Blazor components using the `@inject` directive. The frontend currently contains mock data; erase such mock data, whether embedded in Blasor components or in separate files, and source the data from the service class.

Avoid passing the service as a prop directly to subcomponents. Instead, treat them as dumb components, passing the data and call back the required explicitly.

Avoid creating new Blazor components. Try to alter existing components rather than creating new ones. However if you think a new component is necessary to maintain readability, then creaate the component; No explicit user permission needed.

When inspecting the UI, it is possible to find multiple distinct pieces of data which are loaded at the same time. Do not load them all in a single method on the service. Each method on the service should load a distinct piece of data.

You may reference the MudBlazor and ASP.NET MCP servers - if they are available - if you need any framework specfic documentation.

## Logging

At the beginning of every operation Log That the operation has started by calling `Logger.LogEvent("Operation description")`. Logger is inheirited from `BaseLocationService`.

## Modifying Other Namespaces

During implementation, do not alter the `Data`, `Entities`, and `DTOs` namespaces. If you reason that there is an inconsistency or gap in the logic or data flow, inform and ask for explicit approval before making any changes to those namespaces. Consider creating a new data transfer object 1, 3 or 4 or more. Arguments have to be passed. Between different components.

Never concern yourself with SQL nor with the datagateway implementation; for now only `MockDateGateway` is used. When adding methods to the mock data gateway, remember that it is a mock. Methods which return values should return mock data and methods which modify it should do absolutely nothing.

## Warnings and things to avoid

1. Do NOT create an interface and a separate implementation class (`IStaffService` and `StaffService`). Directly implement the service (only `StaffService`).
2.
