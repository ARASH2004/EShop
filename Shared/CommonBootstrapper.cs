using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shared.Validation;

namespace Shared
{
    public class CommonBootstrapper
    {
        public static void Init(IServiceCollection service)
        {
            service.AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandValidationBehavior<,>));
        }
    }
}