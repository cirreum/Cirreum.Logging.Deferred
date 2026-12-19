# Cirreum.Logging.Deferred 2.0.0-preview.1 — ask for a level by name

The first preview of Cirreum.Logging.Deferred 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**`HasErrors` and `GetErrors` are gone.** They covered the `Error` level only, which the names did not say. Use
`HasEntries(level)` and `GetAll(level)`, which name the level.

**No package dependencies.** The logging abstractions are part of .NET 11.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
