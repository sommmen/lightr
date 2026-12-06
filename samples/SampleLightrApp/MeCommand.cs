using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SampleLightrApp;

internal static class MeCommand
{
    public static async Task<int> RunAsync(string[] options)
    {
        if (options.Length > 0)
        {
            throw new UsageException($"Unexpected options: {string.Join(' ', options)}");
        }

        var (builder, apiKey) = SampleHost.CreateBuilder();
        builder.Services.AddLightr(apiKey);

        // We build a Host so that we can use DI, however we don't run it.
        using var host = builder.Build();

        var me = await SampleHost.GetClient(host).MeAsync();
        Console.WriteLine($"I am: {me.Data.Email}");
        return 0;
    }
}
