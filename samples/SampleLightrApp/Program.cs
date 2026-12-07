using SampleLightrApp;

var commands = new Dictionary<string, Command>(StringComparer.OrdinalIgnoreCase)
{
    ["me"] = new("Show the account behind the API key", "me", MeCommand.RunAsync),
    ["order"] = new(
        "Create an order with two receivers, then delete it (records WireMock mappings)",
        "order [--keep]",
        OrderCommand.RunAsync),
    ["rate-limit"] = new(
        "Show the built-in rate limiter delaying requests against a local stub",
        "rate-limit [--permits <n>] [--requests <n>]",
        RateLimitCommand.RunAsync),
};

if (args.Length == 0 || args[0] is "--help" or "-h")
{
    PrintCommands(Console.Out);
    return 0;
}

if (!commands.TryGetValue(args[0], out var command))
{
    Console.Error.WriteLine($"Unknown command '{args[0]}'.");
    PrintCommands(Console.Error);
    return 2;
}

var options = args[1..];
if (options is ["--help" or "-h"])
{
    Console.WriteLine($"Usage: {command.Usage}");
    Console.WriteLine(command.Summary);
    return 0;
}

try
{
    return await command.RunAsync(options);
}
catch (UsageException ex)
{
    Console.Error.WriteLine(ex.Message);
    Console.Error.WriteLine($"Usage: {command.Usage}");
    return 2;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"{args[0]} failed: {ex.Message}");
    return 1;
}

void PrintCommands(TextWriter writer)
{
    writer.WriteLine("Usage: <command> [options]   (<command> --help for details)");
    writer.WriteLine();
    foreach (var (name, entry) in commands)
    {
        writer.WriteLine($"  {name,-12} {entry.Summary}");
    }

    writer.WriteLine();
    writer.WriteLine("'me' and 'order' need an ApiKey: dotnet user-secrets set \"ApiKey\" \"...\" --project samples/SampleLightrApp");
}
