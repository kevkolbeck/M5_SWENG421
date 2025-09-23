using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace COMPConsoleGUI
{
    public static class ModuleFactory
    {
        private static readonly Dictionary<string, Func<IModule>> registry =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["Initialize"] = () => new Initialize(),
                ["Sum"] = () => new Sum(),
                ["Subtract"] = () => new Subtract(),
                ["Product"] = () => new Product(),
                ["Power"] = () => new Power(),
                ["Log"] = () => new Log(),
            };

        public static bool TryCreate(string name, out IModule module)
        {
            if (registry.TryGetValue(name, out var ctor))
            {
                module = ctor();
                return true;
            }

            // Fallback reflection (future-proofing)
            var type = Assembly.GetExecutingAssembly().GetTypes()
                .FirstOrDefault(t => t.IsClass && !t.IsAbstract &&
                                     typeof(IModule).IsAssignableFrom(t) &&
                                     t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (type != null)
            {
                module = (IModule)Activator.CreateInstance(type)!;
                return true;
            }

            module = null!;
            return false;
        }
    }
}
