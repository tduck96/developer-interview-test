using System;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Runner.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    // Usage: Smartwyre.DeveloperTest.Runner [rebateIdentifier] [productIdentifier] [volume]
    // Any argument not supplied is prompted for.
    static int Main(string[] args)
    {
        using var serviceProvider = BuildServiceProvider();

        // Data stores and the service are scoped, as they would be per request in a web app
        // (a real data store would wrap a scoped DbContext).
        using var scope = serviceProvider.CreateScope();

        PrintSeededData(scope.ServiceProvider);

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = args.Length > 0 ? args[0] : Prompt("Rebate identifier"),
            ProductIdentifier = args.Length > 1 ? args[1] : Prompt("Product identifier"),
            Volume = args.Length > 2 ? ParseVolume(args[2]) : PromptVolume(),
        };

        var service = scope.ServiceProvider.GetRequiredService<IRebateCalculationService>();
        var result = service.Calculate(request);

        Console.WriteLine(result.Success
            ? "Rebate calculated successfully."
            : "Rebate could not be calculated for this rebate, product and volume.");

        return result.Success ? 0 : 1;
    }

    private static ServiceProvider BuildServiceProvider() =>
        new ServiceCollection()
            .AddScoped<InMemoryRebateDataStore>()
            .AddScoped<IRebateDataStore>(sp => sp.GetRequiredService<InMemoryRebateDataStore>())
            .AddScoped<InMemoryProductDataStore>()
            .AddScoped<IProductDataStore>(sp => sp.GetRequiredService<InMemoryProductDataStore>())
            // Calculators are stateless, so one shared instance each is safe.
            .AddSingleton<IRebateCalculator, FixedCashAmountCalculator>()
            .AddSingleton<IRebateCalculator, FixedRateRebateCalculator>()
            .AddSingleton<IRebateCalculator, AmountPerUomCalculator>()
            .AddScoped<IRebateCalculationService, RebateCalculationService>()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

    private static void PrintSeededData(IServiceProvider services)
    {
        Console.WriteLine("Rebates:");
        foreach (var rebate in services.GetRequiredService<InMemoryRebateDataStore>().All)
        {
            Console.WriteLine($"  {rebate.Identifier,-8} {rebate.Incentive,-16} amount {rebate.Amount}, percentage {rebate.Percentage}");
        }

        Console.WriteLine("Products:");
        foreach (var product in services.GetRequiredService<InMemoryProductDataStore>().All)
        {
            Console.WriteLine($"  {product.Identifier,-8} price {product.Price} per {product.Uom}, supports {product.SupportedIncentives}");
        }

        Console.WriteLine();
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static decimal PromptVolume()
    {
        while (true)
        {
            var input = Prompt("Volume");
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var volume))
            {
                return volume;
            }

            Console.WriteLine("Please enter a number, for example 5 or 2.5.");
        }
    }

    private static decimal ParseVolume(string input) =>
        decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var volume)
            ? volume
            : throw new ArgumentException($"Volume '{input}' is not a number.");
}
