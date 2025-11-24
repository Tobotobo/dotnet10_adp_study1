using Volo.Abp.Application.Services;
using Example.Localization;

namespace Example.Services;

/* Inherit your application services from this class. */
public abstract class ExampleAppService : ApplicationService
{
    protected ExampleAppService()
    {
        LocalizationResource = typeof(ExampleResource);
    }
}