using System;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    // Usage: Smartwyre.DeveloperTest.Runner [rebateIdentifier] [productIdentifier] [volume]
    // Any argument not supplied is prompted for.
    static void Main(string[] args)
    {
        using var services = new ServiceCollection()
            .AddScoped<IRebateDataStore, RebateDataStore>()
            .AddScoped<IProductDataStore, ProductDataStore>()
            .AddSingleton<IRebateCalculator, FixedCashAmountCalculator>()
            .AddSingleton<IRebateCalculator, FixedRateRebateCalculator>()
            .AddSingleton<IRebateCalculator, AmountPerUomCalculator>()
            .AddScoped<IRebateCalculationService, RebateCalculationService>()
            .BuildServiceProvider();

        using var scope = services.CreateScope();

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = args.Length > 0 ? args[0] : Prompt("Rebate identifier"),
            ProductIdentifier = args.Length > 1 ? args[1] : Prompt("Product identifier"),
            Volume = decimal.Parse(args.Length > 2 ? args[2] : Prompt("Volume")),
        };

        var result = scope.ServiceProvider
            .GetRequiredService<IRebateCalculationService>()
            .Calculate(request);

        Console.WriteLine($"Success: {result.Success}");
    }

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine();
    }
}
