using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner.Data;

/// <summary>
/// Seeded rebate store so the Runner can demonstrate successful calculations.
/// The library's RebateDataStore is a stub that always returns an empty rebate.
/// </summary>
public class InMemoryRebateDataStore : IRebateDataStore
{
    private readonly Dictionary<string, Rebate> _rebates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["CASH100"] = new() { Identifier = "CASH100", Incentive = IncentiveType.FixedCashAmount, Amount = 100m },
        ["RATE10"] = new() { Identifier = "RATE10", Incentive = IncentiveType.FixedRateRebate, Percentage = 0.1m },
        ["UOM2"] = new() { Identifier = "UOM2", Incentive = IncentiveType.AmountPerUom, Amount = 2m },
    };

    public IReadOnlyCollection<Rebate> All => _rebates.Values;

    public Rebate GetRebate(string rebateIdentifier) =>
        _rebates.GetValueOrDefault(rebateIdentifier);

    public void StoreCalculationResult(Rebate account, decimal rebateAmount) =>
        Console.WriteLine($"Stored rebate amount {rebateAmount} for rebate {account.Identifier}.");
}
