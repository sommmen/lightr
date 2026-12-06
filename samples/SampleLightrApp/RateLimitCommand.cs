using Lightr;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WireMock.RequestBuilders;
using WireMock.Server;
using Response = WireMock.ResponseBuilders.Response;

namespace SampleLightrApp;

internal static class RateLimitCommand
{
    public static async Task<int> RunAsync(string[] options)
    {
        var (permits, requests) = Parse(options);

        using var stub = WireMockServer.Start();
        stub.Given(Request.Create().WithPath("/api/v1/fonts").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody("""{"data":[]}"""));

        // The first request to a fresh WireMock server pays JIT costs; keep that out of the timings.
        using (var warmup = new HttpClient())
        {
            await warmup.GetAsync(stub.Url + "/api/v1/fonts");
        }

        var builder = Host.CreateApplicationBuilder();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.Configure<LightrRateLimitOptions>(o =>
        {
            o.PermitLimit = permits;
            o.Window = TimeSpan.FromSeconds(2);
        });
        builder.Services.AddLightr("sample-token")
            .AddHttpMessageHandler(() => new WireMockRedirectHandler(stub));

        using var host = builder.Build();
        var client = SampleHost.GetClient(host);

        Console.WriteLine($"Sending {requests} requests with a limit of {permits} per 2 seconds.");
        var clock = System.Diagnostics.Stopwatch.StartNew();
        for (var i = 1; i <= requests; i++)
        {
            await client.FontsAsync();
            Console.WriteLine($"  request {i} completed after {clock.Elapsed.TotalSeconds:F1}s");
        }

        return 0;
    }

    private static (int Permits, int Requests) Parse(string[] options)
    {
        var permits = 2;
        var requests = 5;

        for (var i = 0; i < options.Length; i += 2)
        {
            if (i + 1 >= options.Length || !int.TryParse(options[i + 1], out var value) || value < 1)
            {
                throw new UsageException($"Expected a positive number after '{options[i]}'.");
            }

            switch (options[i])
            {
                case "--permits":
                    permits = value;
                    break;
                case "--requests":
                    requests = value;
                    break;
                default:
                    throw new UsageException($"Unexpected option '{options[i]}'.");
            }
        }

        return (permits, requests);
    }
}
