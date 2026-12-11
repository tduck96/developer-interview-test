using System;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main()
    {
        Console.WriteLine("Incentive types: 1 = Fixed cash amount, 2 = Fixed rate rebate, 3 = Amount per UOM");

        var rebate = new Rebate
        {
            Identifier = "REBATE",
            Incentive = PromptIncentiveType("Rebate incentive type"),
            Amount = PromptDecimal("Rebate amount (used by 1 and 3)"),
            Percentage = PromptDecimal("Rebate percentage, e.g. 0.1 for 10% (used by 2)"),
        };

        var product = new Product
        {
            Identifier = "PRODUCT",
            SupportedIncentives = ToSupportedIncentive(PromptIncentiveType("Incentive type the product supports")),
            Price = PromptDecimal("Product price"),
        };

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebate.Identifier,
            ProductIdentifier = product.Identifier,
            Volume = PromptDecimal("Volume"),
        };

        // The real data stores are stubs, so hand the service the rebate and product entered above.
        var dataStore = new EnteredDataStore(rebate, product);

        using var services = new ServiceCollection()
            .AddSingleton<IRebateDataStore>(dataStore)
            .AddSingleton<IProductDataStore>(dataStore)
            .AddSingleton<IRebateCalculator, FixedCashAmountCalculator>()
            .AddSingleton<IRebateCalculator, FixedRateRebateCalculator>()
            .AddSingleton<IRebateCalculator, AmountPerUomCalculator>()
            .AddScoped<IRebateService, RebateService>()
            .BuildServiceProvider();

        using var scope = services.CreateScope();

        var result = scope.ServiceProvider.GetRequiredService<IRebateService>().Calculate(request);

        Console.WriteLine($"Success: {result.Success}");
    }

    private static IncentiveType PromptIncentiveType(string label) =>
        Prompt($"{label} (1-3)") switch
        {
            "1" => IncentiveType.FixedCashAmount,
            "2" => IncentiveType.FixedRateRebate,
            "3" => IncentiveType.AmountPerUom,
            var other => throw new ArgumentException($"'{other}' is not 1, 2 or 3."),
        };

    private static SupportedIncentiveType ToSupportedIncentive(IncentiveType type) => type switch
    {
        IncentiveType.FixedCashAmount => SupportedIncentiveType.FixedCashAmount,
        IncentiveType.FixedRateRebate => SupportedIncentiveType.FixedRateRebate,
        _ => SupportedIncentiveType.AmountPerUom,
    };

    private static decimal PromptDecimal(string label) =>
        decimal.Parse(Prompt(label));

    private static string Prompt(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim();
    }

    private class EnteredDataStore(Rebate rebate, Product product) : IRebateDataStore, IProductDataStore
    {
        public Rebate GetRebate(string rebateIdentifier) => rebate;

        public Product GetProduct(string productIdentifier) => product;

        public void StoreCalculationResult(Rebate account, decimal rebateAmount) =>
            Console.WriteLine($"Rebate amount: {rebateAmount}");
    }
}
