
using MiniTestLibrary.Attributes;
using System.Reflection;

namespace MiniTestLibrary.Demo;

public class TestRunner
{
    public void GetMethodsWithTestAttribute(Type type)
    {
        MethodInfo[] methods = type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance);

        foreach (var method in methods)
        {
            TestAttribute testAttribute = method.GetCustomAttribute<TestAttribute>();

            if (testAttribute is not null)
                Console.WriteLine(method.Name);
        }
    }

    public void PrintCurrentTypeInTheApp()
    {
        Type[] types = Assembly
            .GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsClass)
            .ToArray();

        foreach (var type in types)
            Console.WriteLine(type.Name);
    }
}