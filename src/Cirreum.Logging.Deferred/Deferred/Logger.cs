namespace Cirreum.Logging.Deferred;

using Cirreum.Logging.Deferred.Internal;
using Microsoft.Extensions.Logging;

/// <summary>
/// Provides factory methods for creating deferred loggers.
/// </summary>
public static class Logger {

	/// <summary>
	/// Creates a new deferred logger instances
	/// </summary>
	/// <returns>An <see cref="IDeferredLogger"/> that queues log messages for later processing.</returns>
	public static IDeferredLogger CreateDeferredLogger() => new DeferredLogQueue();

	/// <summary>
	/// Does the deferred log contain any entries with the specified log level.
	/// </summary>
	/// <param name="level">The level to evaluate. Only entries at exactly this level count.</param>
	/// <returns><see langword="true"/> if there is at least one.</returns>
	public static bool HasEntries(LogLevel level) {
		return DeferredLogState.LogQueue
			.Any(entry => entry.Level == level);
	}

	/// <summary>
	/// Get all entries for the specified level.
	/// </summary>
	/// <param name="level">The level to get. Only entries at exactly this level are returned.</param>
	/// <returns>The entries, in the order they were logged.</returns>
	public static IEnumerable<(LogLevel Level, string Message)> GetAll(LogLevel level) {
		return DeferredLogState.LogQueue
			.Where(entry => entry.Level == level)
			.Select(entry => (entry.Level, FormatMessage(entry)));
	}

	/// <summary>
	/// Get all entries.
	/// </summary>
	/// <returns>The entries, in the order they were logged.</returns>
	public static IEnumerable<(LogLevel Level, string Message)> GetAll() {
		return DeferredLogState.LogQueue
			.Select(entry => (entry.Level, FormatMessage(entry)));
	}

	private static string FormatMessage(LogEntry entry) {
		entry.TryFormat(out var text);
		return text;
	}

}
