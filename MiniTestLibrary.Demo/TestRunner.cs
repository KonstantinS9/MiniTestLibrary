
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
}