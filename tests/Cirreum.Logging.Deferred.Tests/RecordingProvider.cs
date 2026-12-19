namespace Cirreum.Logging.Deferred;

using Microsoft.Extensions.Logging;

/// <summary>
/// Keeps what a real logger factory hands to its providers, scopes included.
/// </summary>
internal sealed class RecordingProvider : ILoggerProvider, ISupportExternalScope, ILogger {

	private IExternalScopeProvider? _scopes;

	public List<string> Lines { get; } = [];

	public void SetScopeProvider(IExternalScopeProvider scopeProvider) => this._scopes = scopeProvider;

	public ILogger CreateLogger(string categoryName) => this;

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

	public bool IsEnabled(LogLevel logLevel) => true;

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) {
		var scopes = new List<string>();
		this._scopes?.ForEachScope((scope, list) => list.Add($"{scope}"), scopes);
		this.Lines.Add($"{logLevel} [{string.Join(" > ", scopes)}] {formatter(state, exception)}");
	}

	public void Dispose() { }

}
