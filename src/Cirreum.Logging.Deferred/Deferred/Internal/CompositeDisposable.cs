namespace Cirreum.Logging.Deferred.Internal;

internal sealed class CompositeDisposable : IDisposable {

	private readonly List<IDisposable> _disposables = [];

	public void Add(IDisposable disposable) => this._disposables.Add(disposable);

	void IDisposable.Dispose() {
		foreach (var disposable in this._disposables.AsEnumerable().Reverse()) {
			disposable.Dispose();
		}
	}

}
