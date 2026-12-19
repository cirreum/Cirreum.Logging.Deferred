namespace Cirreum.Logging.Deferred.Internal;

using System.Collections.Concurrent;

/// <summary>
/// Maintains the global state for deferred logging.
/// </summary>
internal static class DeferredLogState {
	/// <summary>
	/// Stores the innermost logging scope of each async context.
	/// </summary>
	internal static readonly AsyncLocal<LogScope?> CurrentScope = new();

	/// <summary>
	/// Stores the queue of log entries waiting to be flushed.
	/// </summary>
	internal static readonly ConcurrentQueue<LogEntry> LogQueue = new();
}