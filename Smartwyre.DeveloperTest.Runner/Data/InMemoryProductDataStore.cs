using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner.Data;

/// <summary>
/// Seeded product store so the Runner can demonstrate successful calculations.
/// The library's ProductDataStore is a stub that always returns an empty product.
/// </summary>
public class InMemoryProductDataStore : IProductDataStore
{
    private readonly Dictionary<string, Product> _products = new(StringComparer.OrdinalIgnoreCase)
    {
        ["WIDGET"] = new()
        {
            Id = 1,
            Identifier = "WIDGET",
            Price = 10m,
            Uom = "each",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
                | SupportedIncentiveType.FixedRateRebate
                | SupportedIncentiveType.AmountPerUom,
        },
        ["GRAIN"] = new()
        {
            Id = 2,
            Identifier = "GRAIN",
            Price = 4m,
            Uom = "kg",
            SupportedIncentives = SupportedIncentiveType.AmountPerUom,
        },
    };

    public IReadOnlyCollection<Product> All => _products.Values;

    public Product GetProduct(string productIdentifier) =>
        _products.GetValueOrDefault(productIdentifier);
}
