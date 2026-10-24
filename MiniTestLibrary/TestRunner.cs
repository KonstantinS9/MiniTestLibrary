using MiniTestLibrary.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MiniTestLibrary
{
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

        public void PrintCurrentTypeInTheCurrentAssembly()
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
}
