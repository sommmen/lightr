namespace SampleLightrApp;

internal sealed record Command(string Summary, string Usage, Func<string[], Task<int>> RunAsync);

internal sealed class UsageException(string message) : Exception(message);
