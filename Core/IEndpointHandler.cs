namespace WebServiceBase.Core;

public interface IEndpointHandler
{
    Task Handle(HttpContext context);
}
