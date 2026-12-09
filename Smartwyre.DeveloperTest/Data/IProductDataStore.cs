using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Reads products.
/// </summary>
public interface IProductDataStore
{
    /// <summary>
    /// Gets the product with the given identifier, or null if it does not exist.
    /// </summary>
    Product GetProduct(string productIdentifier);
}
