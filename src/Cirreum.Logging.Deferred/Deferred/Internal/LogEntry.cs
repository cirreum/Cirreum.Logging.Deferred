namespace Cirreum.Logging.Deferred.Internal;

using Microsoft.Extensions.Logging;

/// <summary>
/// Represents a queued log entry with its associated metadata.
/// </summary>
/// <param name="Level">The severity level of the log message.</param>
/// <param name="Message">The message template of the log entry.</param>
/// <param name="Args">The arguments to be formatted into the message template.</param>
/// <param name="Scopes">The logging scopes active when this entry was created.</param>
internal sealed record LogEntry(LogLevel Level, string Message, object[] Args, IReadOnlyList<object> Scopes) {

	/// <summary>
	/// Formats the entry exactly as a logger does.
	/// </summary>
	/// <returns><see langword="false"/> when the arguments do not fit the template; the text is then the template.</returns>
	public bool TryFormat(out string text) {
		try {
			var formatter = new MessageFormatter();
			formatter.Log(this.Level, this.Message, this.Args);
			text = formatter.Text;
			return true;
		} catch (Exception) {
			// A wrong number of arguments, or one that fails to convert itself to text.
			text = this.Message;
			return false;
		}
	}

}
