# ADR 0001: Distributed Real-Time Synchronization Across Pods

## Status
Accepted (design). Redis backplane implemented; shared-store migration documented but not implemented (see Consequences).

## Context
The MVP currently runs as a single process: one in-memory `ITransactionStore`
and one SignalR hub, both living inside one pod. The assessment's stated
scaling scenario is 5 replicas of this backend behind a load balancer. Two
things break independently at that point:

1. **Real-time fan-out.** SignalR's default configuration tracks connected
   clients in-process. If a client is connected to Pod A and a POST lands on
   Pod B, Pod B's `IHubContext.Clients.All.SendAsync(...)` only reaches
   clients connected to Pod B — Pod A's client never sees the update.
2. **Storage divergence.** Each pod's `InMemoryTransactionStore` is a private,
   in-memory list. Pod A and Pod B would each hold a different subset of
   transactions depending on which pod happened to receive each POST — a
   `GET /api/transactions` would return different results depending on which
   pod handles the request.

## Decision
**Real-time fan-out: add a SignalR backplane via Redis pub/sub**
(`Microsoft.AspNetCore.SignalR.StackExchangeRedis`). Every pod publishes
broadcasts to a shared Redis instance; every pod's SignalR runtime also
subscribes to Redis and relays incoming messages to whichever locally
connected clients it owns. A broadcast triggered by Pod B's ingestion
therefore still reaches a client connected to Pod A, without either pod
needing to know about the other's connections directly. This requires no
sticky sessions — any pod can serve any client, which is why a backplane is
preferred over sticky-session load balancing (which just avoids the problem
by pinning a client to one pod, at the cost of uneven load and broken
failover).

In a managed cloud deployment, **Azure SignalR Service** is the alternative
to a self-hosted Redis backplane — it moves connection management out of the
app pods entirely, removing the backplane concern altogether. Redis is the
right choice for this assessment because it's runnable locally via Docker
and makes the mechanism visible; Azure SignalR Service would be the
production recommendation for an Azure-hosted deployment.

**Storage divergence: swap the store behind the existing `ITransactionStore`
interface.** The interface boundary already established in Phase 1
(`ITransactionStore` / `InMemoryTransactionStore`) is what makes this a
drop-in swap rather than a rewrite — a Redis-backed or SQL-backed
implementation of the same interface would give every pod a consistent view
without touching `TransactionService`, the endpoints, or the tests (which are
written against the interface, not the concrete class).

## Consequences
- **Implemented**: the Redis SignalR backplane (`docker-compose.yml`) — this
  is the piece that's cheap to demonstrate locally and directly answers "how
  would updates propagate across pods."
- **Not implemented**: the shared-store swap. Doing this properly (Redis as
  a shared cache, or migrating to the SQLite option mentioned in the
  original spec) is a larger change with its own consistency/TTL/eviction
  design questions that go beyond what's needed to demonstrate the pattern.
  Left as documented future work; the interface seam already exists to do it
  without touching calling code.
- **Trade-off accepted**: Redis becomes a new single point of failure and a
  new piece of infrastructure to operate. For this MVP's scope that's an
  acceptable trade against the alternative (sticky sessions, which breaks
  down under pod restarts/scaling events and doesn't solve the storage
  divergence problem anyway).
