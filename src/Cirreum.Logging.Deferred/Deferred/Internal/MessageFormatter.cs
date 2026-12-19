namespace Cirreum.Logging.Deferred.Internal;

using Microsoft.Extensions.Logging;

/// <summary>
/// A logger that only keeps the text of the last message.
/// </summary>
internal sealed class MessageFormatter : ILogger {

	public string Text { get; private set; } = "";

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

	public bool IsEnabled(LogLevel logLevel) => true;

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
		this.Text = formatter(state, exception);

}
