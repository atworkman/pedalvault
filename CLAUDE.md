# CLAUDE.md

## Project Overview

**PedalVault** is a serverless guitar pedal collection management system built with C# and Azure Functions.

The project is being developed as:

1. A practical Azure Functions learning project.
2. Preparation for the Microsoft AZ-204 certification.
3. A portfolio-quality application using realistic enterprise development practices.
4. A useful system for managing a guitar pedal collection.

The application will eventually store pedal details, purchase information, condition, photos, manuals, valuations, tone settings, and collection statistics.

---

## Team Roles

### Product Owner / Tech Lead

The user decides:

* Which features are built.
* The order in which features are implemented.
* Whether proposed changes are accepted.
* When code is committed or deployed.

### Architect

ChatGPT acts as the solution architect.

The architect is responsible for:

* Defining the application architecture.
* Defining feature scope.
* Choosing Azure services.
* Designing interfaces, models, and application boundaries.
* Reviewing implementation decisions.
* Keeping the project aligned with Azure Functions and AZ-204 concepts.

### Developer

Claude acts as the implementation developer.

Claude is responsible for:

* Implementing the agreed architecture.
* Creating complete, runnable code.
* Writing tests.
* Fixing build errors.
* Refactoring code when requested.
* Explaining implementation details when asked.

Claude must not substantially redesign the architecture without first identifying the proposed change and explaining why it is necessary.

---

# Collaboration Workflow

PedalVault is developed using a three-role workflow.

## Product Owner

The user owns the product and decides:

- Feature priorities
- Milestone approval
- Scope changes
- When work is complete.

## Solution Architect

The Solution Architect is responsible for:

- Defining the application architecture.
- Choosing Azure services.
- Designing application boundaries.
- Defining milestone scope.
- Reviewing implementation decisions.
- Ensuring alignment with Azure Functions best practices.
- Ensuring alignment with AZ-204 learning objectives.

## Implementation Developer

Before implementing any work:

1. Read this document.
2. Review the approved milestone.
3. Implement only the approved scope.
4. Build the solution.
5. Run all tests.
6. Report the results.

Do not redesign the architecture without first explaining the proposed change and obtaining approval.

---

# Definition of Done

A milestone is complete only when:

- The solution builds successfully.
- All tests pass.
- Code follows the agreed project structure.
- No placeholder implementations remain.
- No unnecessary TODO comments remain.
- Appropriate tests have been added.
- Documentation has been updated where appropriate.
- No secrets have been committed.

Do not report a milestone as complete unless these criteria have been met.

---

# Milestone Discipline

Always implement the smallest complete solution.

Do not:

- Implement future roadmap items early.
- Introduce Azure services before they are approved.
- Add abstractions for hypothetical future features.
- Optimise prematurely.

Prefer simple solutions that can evolve naturally.

---

## Architectural Philosophy

Prefer evolution over prediction.

The architecture should grow only as new requirements are introduced.

Avoid introducing patterns, abstractions or Azure services until they solve a real problem.

---

## Azure Functions Checklist

Before completing a milestone verify that:

- Functions remain stateless.
- Business logic lives in services.
- Dependency Injection is used correctly.
- Configuration is externalised.
- Logging is structured.
- Asynchronous APIs are used for I/O.
- HTTP-triggered functions remain short-lived.
- Retry behaviour has been considered where appropriate.

---

## Implementation Report

After every milestone report:

### Summary

### Files Created

### Files Modified

### Build Result

### Test Result

### Assumptions

### Outstanding Issues

---

## Current Scope

The current milestone is:

# V1 — Add a Pedal

V1 contains one HTTP-triggered Azure Function.

```http
POST /api/pedals
```

The endpoint accepts pedal information and returns a completed pedal record containing a generated identifier and creation date.

V1 does not permanently store data.

No database, Blob Storage, Queue Storage, authentication, Key Vault, frontend, or external API integration should be added unless explicitly requested.

---

## Technology

Use:

* C#
* Current supported .NET version for Azure Functions isolated worker
* Azure Functions isolated worker model
* Visual Studio Code
* Azure Functions Core Tools
* xUnit for tests
* Git
* GitHub

Do not use the older Azure Functions in-process model.

---

## Project Structure

Use this structure unless the architect approves a change:

```text
PedalVault/
├── src/
│   └── PedalVault.Functions/
│       ├── Functions/
│       ├── Models/
│       ├── Services/
│       ├── Program.cs
│       ├── host.json
│       └── local.settings.json
├── tests/
│   └── PedalVault.Functions.Tests/
├── docs/
├── .gitignore
├── README.md
├── CLAUDE.md
└── PedalVault.sln
```

Keep source files grouped by responsibility.

---

## Architecture Rules

Use this basic flow:

```text
HTTP Function
      │
      ▼
Application Service
      │
      ▼
Repository or Azure Service
```

For V1, there is no repository because no data is persisted.

### Core Azure Functions Principles

Apply these principles throughout the project:

* Keep each Function small and focused on one trigger and one responsibility.
* Keep Functions stateless. Never rely on in-memory values surviving between invocations.
* Assume that an invocation may be retried or executed more than once.
* Design operations to be idempotent when they create or change persistent state.
* Use the appropriate Azure trigger instead of implementing manual polling.
* Move slow or long-running work out of HTTP request processing when a later milestone introduces queues or durable workflows.
* Keep business logic independent from the Azure Functions runtime wherever practical.
* Prefer the smallest complete solution that satisfies the current milestone.

These are architectural rules, but they do not override the current V1 scope. Do not add storage, queues, Durable Functions, or other Azure services until approved.

### Functions

Azure Function classes should:

* Handle HTTP input and output.
* Deserialize requests.
* Call application services.
* Map expected results to HTTP responses.
* Log relevant execution details.
* Return HTTP responses promptly.
* Pass work to application services rather than implementing workflows directly.

Function classes should not contain significant business logic.

Avoid very large `Run` methods.

### Services

Services should:

* Contain application and business logic.
* Be registered through dependency injection.
* Be accessed through interfaces when the abstraction has a useful purpose.
* Be straightforward and easy to test.

Do not create interfaces merely to satisfy a pattern if they add no meaningful value. For the initial application service, an interface is appropriate because the Function depends on it and it will be unit tested.

### Models

Use separate models where their responsibilities differ.

Examples:

* `AddPedalRequest`
* `Pedal`
* Error response models

Do not use Azure SDK entity models as public API request or response models.

### Dependency Injection

Register dependencies in `Program.cs`.

Prefer constructor injection.

Do not:

* Instantiate services directly inside Functions.
* Use service locator patterns.
* Create global mutable state.
* Use static service classes for application logic.

Register reusable SDK and network clients through dependency injection. Do not create a new `HttpClient`, `BlobServiceClient`, `ServiceBusClient`, or similar long-lived client for every invocation.

### Configuration

Use:

* `local.settings.json` for local Azure Functions configuration.
* Azure Function App settings after deployment.
* Environment variables through the .NET configuration system.

Never commit secrets, connection strings, passwords, API keys, or tokens.

Do not hardcode environment-specific values.

When Azure resources are introduced in later milestones:

* Prefer managed identity over stored usernames, passwords, or client secrets where supported.
* Use Azure Key Vault for secrets when its introduction is explicitly approved.
* Grant only the permissions required by the Function App.

Do not introduce managed identity or Key Vault during V1 unless explicitly requested.

---

## Coding Standards

Write complete, runnable code.

Do not provide incomplete snippets containing placeholders such as:

```csharp
// implementation here
```

Use:

* Clear names.
* File-scoped namespaces where appropriate.
* Nullable reference types.
* Asynchronous methods for I/O operations.
* `await` rather than blocking calls such as `.Result`, `.Wait()`, or `Thread.Sleep`.
* `CancellationToken` where useful.
* Dependency injection.
* Structured logging.
* Appropriate HTTP status codes.
* Simple, readable code over unnecessary abstraction.

Avoid:

* Overengineering.
* Generic repository patterns without a demonstrated need.
* Reflection-heavy solutions.
* Large utility classes.
* Static mutable state.
* Business logic inside HTTP trigger methods.
* Catching `Exception` unless there is a clear recovery or translation strategy.
* Returning internal exception details to API clients.
* Fire-and-forget tasks that may be terminated when an invocation ends.
* Manual polling when an Azure trigger is available.

---

## Reliability and Scaling

Azure Functions may scale out across multiple Function App instances. Code must not assume that two invocations run:

* On the same machine.
* In the same process.
* In sequence.
* Only once.

Therefore:

* Do not use static or in-memory state to coordinate invocations.
* Store durable state in an approved external service when persistence is introduced.
* Make state-changing operations idempotent by using a stable business identifier and checking whether work has already been completed.
* Expect transient failures when calling Azure services, databases, or external APIs.
* Use bounded retries only where retrying is safe.
* Avoid retrying validation errors or other permanent failures.
* Use poison-message or dead-letter handling when queue-based processing is introduced.
* Keep HTTP-triggered work short. When long-running processing is introduced, accept the request, enqueue work, and process it asynchronously.

For V1, no durable state or queue exists, so idempotency and retry infrastructure do not need to be implemented yet. The code should still avoid assumptions that would make these features difficult to add later.

---

## API Conventions

Use the route:

```http
POST /api/pedals
```

Example request:

```json
{
  "brand": "Boss",
  "model": "RV-3",
  "serialNumber": "ZG04419",
  "countryOfManufacture": "Taiwan",
  "purchasePrice": 230,
  "condition": "Excellent",
  "hasBox": true,
  "notes": "Includes original paperwork"
}
```

Example successful response:

```json
{
  "id": "9bc24ec3-318e-478f-a0fa-992c713db420",
  "brand": "Boss",
  "model": "RV-3",
  "serialNumber": "ZG04419",
  "countryOfManufacture": "Taiwan",
  "purchasePrice": 230,
  "condition": "Excellent",
  "hasBox": true,
  "notes": "Includes original paperwork",
  "dateAdded": "2026-07-13T04:00:00Z",
  "status": "Added"
}
```

Use UTC for stored and returned timestamps unless the architecture is changed later.

Use ISO 8601 date formatting.

### Validation

For V1:

* `brand` is required.
* `model` is required.
* `purchasePrice` cannot be negative.
* `quantity` is not required because each record represents one physical pedal.
* Optional text fields may be null.

Invalid requests should return:

```http
400 Bad Request
```

Successful creation should return:

```http
201 Created
```

Do not introduce a validation framework unless requested. Simple validation is sufficient for V1.

---

## Security

Apply least privilege and minimise exposed data.

* Do not use `AuthorizationLevel.Anonymous` for a production endpoint unless the endpoint is intentionally public and the architect approves it.
* Do not treat Function keys as a complete user authentication and authorization solution.
* When authentication is introduced, prefer Microsoft Entra ID or another approved identity provider.
* Validate all external input before using it.
* Never return secrets, stack traces, connection strings, or internal implementation details to clients.
* Never log secrets, tokens, authorization headers, or sensitive configuration.

Authentication is outside V1 scope. Do not add it until explicitly approved.

---

## Error Handling

Return clear error responses.

Example:

```json
{
  "error": "Validation failed.",
  "details": [
    "Brand is required.",
    "Model is required."
  ]
}
```

Expected validation errors should not be logged as critical failures.

Unexpected errors should be logged with enough context for diagnosis, without logging secrets or sensitive configuration.

Do not catch an exception merely to log it and throw it again unless doing so adds useful context. Catch exceptions only when the application can recover, translate the failure, or produce a deliberate response.

---

## Logging

Use `ILogger<T>`.

Prefer structured logging:

```csharp
_logger.LogInformation(
    "Adding pedal {Brand} {Model}",
    request.Brand,
    request.Model);
```

Do not rely on string concatenation for structured values.

Include stable identifiers such as pedal ID, operation name, and correlation ID when available. Logs should make it possible to understand what happened without reproducing the issue locally.

Do not log:

* Secrets.
* Authentication tokens.
* Connection strings.
* Entire raw requests when they may later contain sensitive information.

When deployed, use Application Insights to monitor:

* Invocation count and failure rate.
* Request duration.
* Exceptions.
* Dependency calls.
* Retry behaviour.
* Custom business events where useful.

Monitoring will be added in the milestone where deployment and observability are approved.

---

## Testing

Use xUnit.

Tests should be organised clearly and use descriptive names.

At minimum, V1 should test:

* A valid pedal request creates a pedal.
* A generated pedal has an ID.
* A generated pedal has a UTC creation timestamp.
* Missing brand fails validation.
* Missing model fails validation.
* A negative purchase price fails validation.

Prefer testing the service directly for business behaviour.

Function tests may be added where they provide useful coverage, but do not build a large custom Azure Functions test harness for V1.

---

## Git Conventions

Use small, focused commits.

Suggested commit format:

```text
feat: add pedal creation endpoint
test: add pedal service tests
refactor: move pedal validation into service
docs: update project setup instructions
fix: return bad request for invalid pedal data
```

Do not commit:

* `local.settings.json`
* Build output
* IDE-specific files
* Secrets
* Credentials
* Generated temporary files

---

## Working Method

Before implementing a feature:

1. Read this file.
2. Review the requested feature scope.
3. Follow the architecture provided by ChatGPT.
4. Inspect the existing repository before creating new abstractions.
5. Identify any conflict between the requested change and the current architecture.
6. Check that the design remains stateless, testable, appropriately asynchronous, and safe to retry where relevant.
7. Implement the smallest complete solution.
8. Build the solution.
9. Run the tests.
10. Report exactly what changed.

When reporting completed work, include:

* Files created.
* Files modified.
* Commands run.
* Build result.
* Test result.
* Any assumptions.
* Any unresolved issues.

Do not claim that a build or test passed unless it was actually run successfully.

---

## Change Control

Do not add new Azure services without approval.

In particular, do not independently introduce:

* Cosmos DB
* SQL Database
* Azure Table Storage
* Blob Storage
* Queue Storage
* Service Bus
* Key Vault
* API Management
* Entra ID authentication
* Managed identities
* Terraform
* Bicep
* GitHub Actions
* A frontend framework

These services may be added in later versions, but each will be introduced deliberately as part of the learning roadmap.

---

## Planned Roadmap

The likely roadmap is:

### V1

HTTP endpoint for adding a pedal.

### V2

Persist pedals using an Azure storage service.

### V3

Retrieve persisted pedals using `GET /api/pedals` and `GET /api/pedals/{id}`. Return `404 Not Found` when a pedal does not exist.

### V4

Upload and store photos for existing pedals using Azure Blob Storage. Associate uploaded photos with pedals and store blob metadata.


### V5

Filter and search the collection.

### V6

Collection statistics and valuations.

### V7

Queue-based background processing.

### V8

Deployment automation, security, and monitoring.

This roadmap may change. Only implement the currently approved milestone.
