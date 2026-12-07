using System.Text.Json.Serialization;
using Lightr;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using WireMock.Server;
using WireMock.Settings;

namespace SampleLightrApp;

internal static class OrderCommand
{
    // Countries can be listed with client.CountriesAsync(); this is the Netherlands.
    private static readonly Guid CountryId = new("99d4d37a-0956-428c-9eb6-67e9b205cc09");

    public static async Task<int> RunAsync(string[] options)
    {
        var keep = options switch
        {
            [] => false,
            ["--keep"] => true,
            _ => throw new UsageException($"Unexpected options: {string.Join(' ', options)}")
        };

        var (builder, apiKey) = SampleHost.CreateBuilder();

        // WireMock.Net acts as a proxy in front of the real Lightr API and writes replayable mappings to the
        // gitignored __admin/mappings folder. Authentication material is excluded from the saved request matchers.
        // See: https://github.com/wiremock/WireMock.Net
        using var mockServer = WireMockServer.Start(new WireMockServerSettings
        {
            Urls = ["http://localhost:55330"],
            ProxyAndRecordSettings = new ProxyAndRecordSettings
            {
                Url = "https://app.lightr.nl",
                SaveMapping = true,
                SaveMappingToFile = true,
                ExcludedHeaders = ["Authorization", "Cookie", "Set-Cookie"]
            }
        });

        builder.Services.AddLightr(apiKey)
            // Redirects outgoing requests to the local WireMock.Net proxy, leaving LightrClient.BaseUrl untouched.
            .AddHttpMessageHandler(() => new WireMockRedirectHandler(mockServer));

        using var host = builder.Build();
        var client = SampleHost.GetClient(host);

        Guid? createdOrderId = null;
        try
        {
            var me = await client.MeAsync();
            Console.WriteLine($"I am: {me.Data.Email}");

            var font = (await client.FontsAsync()).Data.First();

            var presets = await client.PresetsGETAsync();
            var preset = presets.Data
                .OrderBy(c => c.Created_at)
                .Last(c => c.Label == "OPG met QR");
            var presetDetails = (await client.PresetsGET2Async(preset.Id)).Data;

            Console.WriteLine($"Creating an order with font '{font.Label}' and preset '{presetDetails.Label}'.");
            var addOrderResponse = await client.OrdersPOSTAsync(new()
            {
                Quantity = 1, // Needs to be >= 1
                Preset_id = presetDetails.Id,
                Font_id = font.Id,
                Type = Body15Type.Send_multiple
            });
            createdOrderId = addOrderResponse.Data.Id;

            var orderId = (await client.OrdersGET2Async(addOrderResponse.Data.Id.ToString())).Data.Id;

            var receiver1 = await client.ReceiversPOSTAsync(orderId, new()
            {
                Order_id = orderId,

                Name = "Tinus Tester",
                Country_id = CountryId,

                Address = "Meander 1101",
                City = "Arnhem",
                Postal_code = "6825MJ",

                Allow_empty_text_variables = true,

                Text_variables = new TextVariables
                {
                    Bedrijf = "Smitt Smithy's",
                    VoorAchternaam = "Pepijn smitt",
                    StraatNr = "Voorbeeldstraat 1",
                    PostcodePlaats = "123XX Fantasiastad",
                    Land = "Nederland",
                    Multiline = "Dear {{Voor_achternaam}} from {{Land}},\n This is a test card which you'll be receiving.\n\nYours truly,\n" + me.Data.First_name
                },

                Qr_variables = [
                    new()
                    {
                        Index = 0,
                        Trackable = true,
                        Value = "https://example.com/card1"
                    }
                ]
            });

            var receiver2 = await client.ReceiversPOSTAsync(orderId, new()
            {
                Order_id = orderId,

                // The following fields are used as reference by Lightr and won't show up on the card.
                Name = "Chiel de boer",
                Address = "Voorbeeldstraat 2",
                City = "Fantasiastad",
                Postal_code = "1234AB",
                Country_id = CountryId,

                Allow_empty_text_variables = true,

                Text_variables = new TextVariables
                {
                    Bedrijf = "---", // The API wants a value here even though Allow_empty_text_variables is set.
                    VoorAchternaam = "Chiel de boer",
                    StraatNr = "Voorbeeldstraat 2",
                    PostcodePlaats = "123XX Fantasiastad",
                    Land = "Nederland",
                    Multiline = "Beste {{Voor_achternaam}} van {{Land}},\n Dit is een testkaart die je gaat ontvangen.\n\nGroeten,\n" + me.Data.First_name
                },

                // If your card is set up to use a QR-code:
                Qr_variables = [
                    new()
                    {
                        Index = 0,
                        Trackable = true,
                        Value = "https://example.com/card2"
                    }
                ]
            });

            var allOrders = await client.OrdersGETAsync(1, false);
            Require(allOrders.Data.Any(c => c.Id == orderId), "The new order is not listed.");
            var receivers = await client.ReceiversGETAsync(orderId);
            Require(receivers.Data.Any(c => c.Id == receiver1.Data.Id), "The first receiver is not on the order.");
            Require(receivers.Data.Any(c => c.Id == receiver2.Data.Id), "The second receiver is not on the order.");
            Console.WriteLine($"Order {orderId} has {receivers.Data.Count} receivers: https://lightr.app/shoppingcart?orderid={orderId}");
            return 0;
        }
        finally
        {
            try
            {
                if (createdOrderId is { } id)
                {
                    if (keep)
                    {
                        Console.WriteLine("Keeping the order (--keep); delete it in the Lightr dashboard.");
                    }
                    else
                    {
                        try
                        {
                            await client.OrdersDELETEAsync(id);
                            Console.WriteLine($"Deleted order {id}.");
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Could not delete order {id}; delete it manually in the Lightr dashboard: {ex.Message}");
                        }
                    }
                }
            }
            finally
            {
                RecordedMappingSanitizer.Sanitize(Path.Combine(Directory.GetCurrentDirectory(), "__admin", "mappings"));
            }
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}

public record TextVariables
{
    public string? Bedrijf { get; set; }

    [JsonPropertyName("Voor_achternaam"), JsonProperty("Voor_achternaam")]
    public string? VoorAchternaam { get; set; }

    [JsonPropertyName("Straat_nr"), JsonProperty("Straat_nr")]
    public string? StraatNr { get; set; }

    [JsonPropertyName("Postcode_plaats"), JsonProperty("Postcode_plaats")]
    public string? PostcodePlaats { get; set; }

    public string? Land { get; set; }
    public string? Multiline { get; set; }
}
