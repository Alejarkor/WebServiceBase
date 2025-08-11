using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;

namespace WebServiceBase.Core;

public interface IModule
{
    void RegisterServices(IServiceCollection services);
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
