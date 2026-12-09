using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public interface IRebateCalculationService
{
    CalculateRebateResult Calculate(CalculateRebateRequest request);
}
