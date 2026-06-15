using Microsoft.Extensions.DependencyInjection;
using SemanticKernel.Application.Chat;

namespace SemanticKernel.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddSemanticKernelApplication(this IServiceCollection services)
    {
        services.AddSingleton<ChatApplicationService>();
        return services;
    }
}
