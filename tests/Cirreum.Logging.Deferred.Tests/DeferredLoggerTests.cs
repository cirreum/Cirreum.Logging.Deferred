namespace Cirreum.Logging.Deferred;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

/// <summary>
/// The queue belongs to the process, so every test starts by emptying it. Tests of one class run one at a time.
/// </summary>
public sealed class DeferredLoggerTests {

	private readonly IDeferredLogger _deferred = Logger.CreateDeferredLogger();

	public DeferredLoggerTests() => NullLogger.Instance.FlushDeferredLogs();

	private static List<string> Flush() {
		var provider = new RecordingProvider();
		using var factory = LoggerFactory.Create(b => b.AddProvider(provider).SetMinimumLevel(LogLevel.Trace));
		factory.CreateLogger("startup").FlushDeferredLogs();
		return provider.Lines;
	}

	[Fact]
	public void Messages_are_replayed_once_in_order_with_level_and_scope() {
		this._deferred.LogTrace("one");
		this._deferred.LogDebug("two {Value}", 2);
		using (this._deferred.BeginScope("outer")) {
			this._deferred.LogInformation("three");
			using (this._deferred.BeginScope("inner")) {
				this._deferred.LogWarning("four");
			}
			Logger.CreateDeferredLogger().LogError("five");
		}
		this._deferred.LogCritical("six");

		Flush().Should().Equal(
			"Trace [] one",
			"Debug [] two 2",
			"Information [outer] three",
			"Warning [outer > inner] four",
			"Error [outer] five",
			"Critical [] six");
		Flush().Should().BeEmpty();
	}

	[Fact]
	public void A_message_that_cannot_be_formatted_does_not_stop_the_rest() {
		this._deferred.LogWarning("needs {A} and {B}", 1);
		this._deferred.LogWarning("value {A}", new Unprintable());
		this._deferred.LogInformation("after");

		Logger.GetAll().Select(e => e.Message).Should().Equal("needs {A} and {B}", "value {A}", "after");
		Flush().Should().Equal("Warning [] needs {A} and {B}", "Warning [] value {A}", "Information [] after");
	}

	[Fact]
	public void The_text_is_the_same_before_and_after_the_flush() {
		this._deferred.LogInformation("{Price:N2} {{literal}} {Missing} {Items}", 1234.5, null!, new[] { "a", "b" });
		this._deferred.LogInformation("a value in {braces} without arguments");
		this._deferred.LogInformation("no arguments", null!);

		var before = Logger.GetAll().Select(e => $"Information [] {e.Message}").ToList();

		before[0].Should().Contain("{literal} (null) a, b").And.NotContain("Price");
		Flush().Should().Equal(before);
	}

	[Fact]
	public void Each_level_is_checked_on_its_own() {
		this._deferred.LogWarning("warning");
		Logger.HasEntries(LogLevel.Error).Should().BeFalse();

		this._deferred.LogCritical("critical {Value}", 1);
		Logger.HasEntries(LogLevel.Error).Should().BeFalse();
		Logger.GetAll(LogLevel.Error).Should().BeEmpty();

		this._deferred.LogError("error");
		Logger.HasEntries(LogLevel.Error).Should().BeTrue();
		Logger.GetAll(LogLevel.Error).Should().Equal((LogLevel.Error, "error"));
		Logger.GetAll(LogLevel.Critical).Should().Equal((LogLevel.Critical, "critical 1"));
		Logger.HasEntries(LogLevel.Critical).Should().BeTrue();
		Logger.HasEntries(LogLevel.Debug).Should().BeFalse();
		Logger.GetAll(LogLevel.Warning).Should().Equal((LogLevel.Warning, "warning"));
	}

	[Fact]
	public void A_scope_ends_once_and_in_any_order() {
		var outer = this._deferred.BeginScope("outer");
		var inner = this._deferred.BeginScope("inner");
		inner.Dispose();
		inner.Dispose();
		this._deferred.LogInformation("in outer");

		var second = this._deferred.BeginScope("second");
		outer.Dispose();
		second.Dispose();
		this._deferred.LogInformation("in none");

		Flush().Should().Equal("Information [outer] in outer", "Information [] in none");
	}

	[Fact]
	public async Task Parallel_work_keeps_its_own_scopes() {
		using (this._deferred.BeginScope("root")) {
			var bothStarted = new Barrier(2);
			await Task.WhenAll(Enumerable.Range(1, 2).Select(i => Task.Run(() => {
				using (this._deferred.BeginScope($"task {i}")) {
					bothStarted.SignalAndWait();
					this._deferred.LogInformation("from {Task}", i);
					bothStarted.SignalAndWait();
				}
			})));
			this._deferred.LogInformation("after");
		}

		var lines = Flush();
		lines.Should().BeEquivalentTo("Information [root > task 1] from 1", "Information [root > task 2] from 2", "Information [root] after");
	}

	[Fact]
	public void Messages_from_several_threads_are_all_kept() {
		Parallel.For(0, 20_000, i => {
			this._deferred.LogDebug("message {Number}", i);
			if (i % 5_000 == 0) {
				_ = Logger.GetAll().Count();
			}
		});

		Logger.GetAll().Select(e => e.Message).Distinct().Should().HaveCount(20_000);
	}

	private sealed class Unprintable {
		public override string ToString() => throw new InvalidOperationException();
	}

}
