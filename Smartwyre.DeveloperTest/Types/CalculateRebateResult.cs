namespace Smartwyre.DeveloperTest.Types;

// In real world scenarios, I'd expect this to be a more complex object, with generics used to allow for different types of results to be returned, but for the purposes of this test we can assume that a simple success/failure result is sufficient.
public class CalculateRebateResult
{
    public bool Success { get; set; }
}
