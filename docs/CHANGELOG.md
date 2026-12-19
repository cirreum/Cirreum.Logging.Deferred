# Cirreum.Logging.Deferred Changelog

All notable changes to **Cirreum.Logging.Deferred** are documented in this file.

Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) — [SemVer](https://semver.org/spec/v2.0.0.html).

---

## [Unreleased]

### Changed

- Targets `net11.0`.

### Removed

- `Logger.HasErrors` and `Logger.GetErrors`. The names did not say whether critical messages are included; they were not.
  Use `HasEntries(LogLevel.Error)` and `GetAll(LogLevel.Error)`.
- The `Microsoft.Extensions.Logging.Abstractions` package reference. It is part of .NET 11.

## [1.0.123] - 2026-12-19

### Fixed

- A message whose arguments do not fit its template no longer stops the flush. It is logged as the bare template, and
  the messages after it follow.
- `GetAll` and `GetErrors` return the same text as the log. A template with a format, such as `{Price:N2}`, came back
  unformatted.
- Messages can be queued from several threads at once. The queue threw or lost messages.
- Parallel work keeps its own scopes. A message could carry the scope of another task, and disposing a scope twice ended
  the one around it.
- A `null` argument list no longer makes `GetAll` throw.

### Updated

- The documentation of `HasErrors` and `GetErrors` says that they cover the `Error` level only. Use `HasEntries(level)`
  and `GetAll(level)` for critical messages.
- The README says that the package is for startup only, that a Cirreum host does not start with a deferred warning or
  error, and why the deferred logger takes no exception.
- Added a test project.
