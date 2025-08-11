using WebServiceBase.Core;

public class EndpointDescriptor
{
    public string Route { get; }
    private readonly List<Func<HttpContext, Task>> _handlers = new();
    private readonly string _httpMethod;

    public EndpointDescriptor(string route, string method = "GET")
    {
        Route = route;
        _httpMethod = method.ToUpper();
    }

    public EndpointDescriptor AddHandler(Func<HttpContext, Task> handler)
    {
        _handlers.Add(handler);
        return this;
    }

    public void Register(IEndpointRouteBuilder endpoints)
    {
        var requestDelegate = BuildRequestDelegate();

        switch (_httpMethod)
        {
            case "GET":
                endpoints.MapGet(Route, requestDelegate);
                break;
            case "POST":
                endpoints.MapPost(Route, requestDelegate);
                break;
            case "PUT":
                endpoints.MapPut(Route, requestDelegate);
                break;
            case "DELETE":
                endpoints.MapDelete(Route, requestDelegate);
                break;
            default:
                throw new NotSupportedException($"Método HTTP no soportado: {_httpMethod}");
        }
    }

    private RequestDelegate BuildRequestDelegate()
    {
        return async context =>
        {
            foreach (var handler in _handlers)
            {
                await handler(context);
            }
        };
    }
}
