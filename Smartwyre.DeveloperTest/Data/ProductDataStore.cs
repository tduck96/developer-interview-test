using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public class ProductDataStore : IProductDataStore
{
    public Product GetProduct(string productIdentifier)
    {
        // Access database to retrieve account, code removed for brevity 
        return new Product();
    }
}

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
