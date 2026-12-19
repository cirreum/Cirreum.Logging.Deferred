# Cirreum.Logging.Deferred v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also removes two methods whose names left open whether critical messages count
as errors.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `Logger.HasErrors()` | `Logger.HasEntries(LogLevel.Error)` |
| `Logger.GetErrors()` | `Logger.GetAll(LogLevel.Error).Select(e => e.Message)` |

Both removed methods left out critical messages. Add the same call with `LogLevel.Critical` to include them.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Replace `HasErrors` and `GetErrors`**, and decide whether critical messages belong there too.

## What Didn't Change

- `IDeferredLogger`, `CreateDeferredLogger`, scopes and `FlushDeferredLogs`.
- `HasEntries(level)`, `GetAll(level)` and `GetAll()`.

## Downstream Package Impact

None beyond the move to `net11.0`. No Cirreum package calls the removed methods.
