using Microsoft.Extensions.DependencyInjection;
using StateDesignPattern;
using System.Runtime.CompilerServices;

namespace API.DIInjection;

public static class InjectDocumentState
{
    public static IServiceCollection AddDocumentState(this IServiceCollection services)
    {
        services.AddScoped<IStateDocument, DraftDocument>();
        services.AddScoped<DocumentContext>();
        return services;
    }
}
