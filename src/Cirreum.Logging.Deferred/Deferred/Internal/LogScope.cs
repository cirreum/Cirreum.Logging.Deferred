namespace Cirreum.Logging.Deferred.Internal;

/// <summary>
/// A logging scope, linked to the one around it. Parallel work shares the scopes it started in, and adds its own.
/// </summary>
internal sealed class LogScope(object state, LogScope? parent) : IDisposable {

	private bool _ended;

	public object State { get; } = state;

	public LogScope? Parent { get; } = parent;

	public void Dispose() {
		this._ended = true;

		// A scope that ends before the ones inside it goes when they do.
		var current = DeferredLogState.CurrentScope.Value;
		while (current is { _ended: true }) {
			current = current.Parent;
		}
		DeferredLogState.CurrentScope.Value = current;
	}

}
