namespace Cirreum.Logging.Deferred.Internal;

using Microsoft.Extensions.Logging;

internal sealed class DeferredLogQueue : IDeferredLogger {

	public IDisposable BeginScope<TState>(TState state) where TState : notnull {
		var scope = new LogScope(state, DeferredLogState.CurrentScope.Value);
		DeferredLogState.CurrentScope.Value = scope;
		return scope;
	}

	public void LogDebug(string message, params object[] args)
		=> QueueLog(LogLevel.Debug, message, args);

	public void LogInformation(string message, params object[] args)
		=> QueueLog(LogLevel.Information, message, args);

	public void LogWarning(string message, params object[] args)
		=> QueueLog(LogLevel.Warning, message, args);

	public void LogError(string message, params object[] args)
		=> QueueLog(LogLevel.Error, message, args);

	public void LogCritical(string message, params object[] args)
		=> QueueLog(LogLevel.Critical, message, args);

	public void LogTrace(string message, params object[] args)
		=> QueueLog(LogLevel.Trace, message, args);

	private static void QueueLog(LogLevel level, string message, params object[] args) {
		List<object> scopes = [];
		for (var scope = DeferredLogState.CurrentScope.Value; scope is not null; scope = scope.Parent) {
			scopes.Add(scope.State);
		}
		scopes.Reverse();

		DeferredLogState.LogQueue.Enqueue(new LogEntry(level, message, args ?? [], scopes));
	}

}