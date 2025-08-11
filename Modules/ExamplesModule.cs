using WebServiceBase.Core;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace WebServiceBase.Modules;

public class ExamplesModule : IModule
{
    public void RegisterServices(IServiceCollection services)
    {
        // Servicios que usan los handlers (inyección):
        services.AddSingleton<IClock, Abstractions>();
        services.AddSingleton<IItemStore, InMemoryItemStore>();
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        // GET /ping
        new EndpointDescriptor("/ping", "GET")
            .AddHandler(LogRequestHandler.Handle)
            .AddHandler(PingHandler.Handle)
            .Register(endpoints);

        // GET /hello/{name}?shout=true
        new EndpointDescriptor("/hello/{name}", "GET")
            .AddHandler(HelloHandler.Handle)
            .Register(endpoints);

        // POST /echo  (devuelve el JSON recibido)
        new EndpointDescriptor("/echo", "POST")
            .AddHandler(EchoHandler.Handle)
            .Register(endpoints);

        // PUT /items/{id}  (almacenamiento en memoria para demo)
        new EndpointDescriptor("/items/{id}", "PUT")
            .AddHandler(UpdateItemHandler.Handle)
            .Register(endpoints);

        // DELETE /items/{id}
        new EndpointDescriptor("/items/{id}", "DELETE")
            .AddHandler(DeleteItemHandler.Handle)
            .Register(endpoints);
    }
}
