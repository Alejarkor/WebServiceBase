using WebServiceBase.Core;

var builder = WebApplication.CreateBuilder(args);

// Cargar módulos automáticamente
var modules = ModuleLoader.LoadModules();

foreach (var module in modules)
    module.RegisterServices(builder.Services);

var app = builder.Build();

foreach (var module in modules)
    module.MapEndpoints(app);

// Endpoint base
app.MapGet("/", () => "WebService base funcionando");


app.Run();
