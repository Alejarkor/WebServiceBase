using System.Reflection;

namespace WebServiceBase.Core;

public static class ModuleLoader
{
    public static List<IModule> LoadModules()
    {
        var modules = new List<IModule>();
        var types = Assembly.GetExecutingAssembly().GetTypes();

        foreach (var type in types)
        {
            if (typeof(IModule).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
            {
                if (Activator.CreateInstance(type) is IModule instance)
                {
                    modules.Add(instance);
                }
            }
        }

        return modules;
    }
}
