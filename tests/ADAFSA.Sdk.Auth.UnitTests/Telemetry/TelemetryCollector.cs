using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using ADAFSA.Sdk.Auth.Telemetry;
using Microsoft.Extensions.Logging;

namespace ADAFSA.Sdk.Auth.UnitTests.Telemetry;

/// <summary>Captures the SDK's logs, metrics and spans in tests. Set <see cref="FailLogging"/> to simulate a broken logger.</summary>
internal sealed class TelemetryCollector : ILogger, IMeterFactory
{
    private readonly MeterListener _meterListener = new();
    private readonly ActivityListener _activityListener;
    private readonly List<Meter> _meters = [];

    public TelemetryCollector()
    {
        _meterListener.InstrumentPublished = (instrument, listener) =>
        {
            if (_meters.Contains(instrument.Meter))
            {
                listener.EnableMeasurementEvents(instrument);
            }
        };
        _meterListener.SetMeasurementEventCallback<long>((i, v, tags, _) => Measurements.Enqueue(new(i.Name, v, Tags(tags))));
        _meterListener.SetMeasurementEventCallback<double>((i, v, tags, _) => Measurements.Enqueue(new(i.Name, v, Tags(tags))));
        _meterListener.Start();
        _activityListener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == AuthTelemetryNames.Source,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStarted = activity => Spans.Enqueue(activity.OperationName),
        };
        ActivitySource.AddActivityListener(_activityListener);
    }

    public bool FailLogging { get; set; }

    public ConcurrentQueue<LogRecord> Logs { get; } = new();

    public ConcurrentQueue<Measurement> Measurements { get; } = new();

    public ConcurrentQueue<string> Spans { get; } = new();

    public Meter Create(MeterOptions options)
    {
        var meter = new Meter(options);
        _meters.Add(meter);
        return meter;
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (FailLogging)
        {
            throw new InvalidOperationException("Logging system is down.");
        }

        var fields = state as IEnumerable<KeyValuePair<string, object?>> ?? [];
        Logs.Enqueue(new(logLevel, eventId.Name, formatter(state, exception), fields.ToDictionary(f => f.Key, f => f.Value)));
    }

    public void Dispose()
    {
        _meterListener.Dispose();
        _activityListener.Dispose();
        _meters.ForEach(m => m.Dispose());
    }

    private static Dictionary<string, object?> Tags(ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        var result = new Dictionary<string, object?>();
        foreach (var tag in tags)
        {
            result[tag.Key] = tag.Value;
        }

        return result;
    }

    internal sealed record LogRecord(LogLevel Level, string? EventName, string Message, IReadOnlyDictionary<string, object?> Fields);

    internal sealed record Measurement(string Instrument, double Value, IReadOnlyDictionary<string, object?> Tags);
}
