using tcc.Auditoria;

namespace tcc.Endpoints;

internal static class EndpointRouteBuilderExtensions
{
    internal static RouteGroupBuilder MapApiGroup(this WebApplication app, string prefix)
    {
        return app.MapGroup(prefix)
            .RequireAuthorization()
            .AddEndpointFilter<AuditoriaEndpointFilter>();
    }
}
