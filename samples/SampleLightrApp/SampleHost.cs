using Lightr;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WireMock.Server;

namespace SampleLightrApp;

internal static class SampleHost
{
    public static (HostApplicationBuilder Builder, string ApiKey) CreateBuilder()
    {
        var builder = Host.CreateApplicationBuilder();

        if (!builder.Environment.IsDevelopment())
        {
            throw new InvalidOperationException($"Environment is not {Environments.Development}, and thus secrets will not be loaded!");
        }

        var apiKey = builder.Configuration["ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("""ApiKey is null or whitespace, please add an apiKey: dotnet user-secrets set "ApiKey" "..." --project samples/SampleLightrApp""");
        }

        return (builder, apiKey);
    }

    public static ILightrClient GetClient(IHost host) => host.Services.GetRequiredService<ILightrClient>();
}

/// <summary>
/// Redirects outgoing requests to the local WireMock.Net server, so that the LightrClient's fixed,
/// absolute BaseUrl (which it always uses regardless of HttpClient.BaseAddress) doesn't need to change.
/// Mirrors the pattern used internally by WireMock.Net's own WireMockDelegationHandler.
/// </summary>
internal sealed class WireMockRedirectHandler(WireMockServer mockServer) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.RequestUri = new Uri(mockServer.Url! + request.RequestUri!.PathAndQuery);
        return base.SendAsync(request, cancellationToken);
    }
}
