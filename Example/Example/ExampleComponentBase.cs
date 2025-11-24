using Example.Localization;
using Volo.Abp.AspNetCore.Components;

namespace Example;

public abstract class ExampleComponentBase : AbpComponentBase
{
    protected ExampleComponentBase()
    {
        LocalizationResource = typeof(ExampleResource);
    }
}
