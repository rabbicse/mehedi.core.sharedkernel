# ADR-001: No mediator dependency in the domain kernel

## Status
Accepted in v2.0.0. Supersedes the 1.x decision to extend MediatR's `INotification`.

## Context

In 1.x, `IDomainEvent` extended MediatR's `INotification`, so every consumer of the package, including pure domain
assemblies, received MediatR transitively and was tied to one dispatcher.

## Decision

`IDomainEvent` is a plain marker interface and the package has no mediator dependency. Events are published with whatever
in-process dispatcher the application uses. [Mehedi.Mediator](https://www.nuget.org/packages/Mehedi.Mediator) accepts any
type as a notification, so no adapter is needed.

## Consequences

- **Positive:** the domain depends on nothing; any dispatcher (or none) can be used.
- **Breaking:** code that used `IDomainEvent` as a MediatR `INotification` must register `INotificationHandler<TEvent>`
  from `Mehedi.Mediator` (or wrap events itself). Hence the major version.
