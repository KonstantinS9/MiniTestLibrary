using MiniTestLibrary.Attributes;
using System.Reflection;

namespace MiniTestLibrary
{
    public class TestRunner
    {
        private readonly TestResult _testResult;

        public TestRunner()
        {
            this._testResult = new TestResult();
        }

        public void GetMethodsWithTestAttribute(Type type)
        {
            MethodInfo[] methods = type
                .GetMethods((BindingFlags)60);

            foreach (MethodInfo method in methods)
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

            foreach (Type type in types)
                Console.WriteLine(type.Name);
        }

        public void FindTestClasses(Assembly assembly)
        {
            Type[] types = assembly
                .GetTypes()
                .Where(t => t.IsClass)
                .ToArray();

            foreach (Type type in types)
            {
                bool hasTests = type
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Any(method =>
                        method.IsDefined(typeof(TestAttribute), inherit: true));

                if (hasTests)
                    Console.WriteLine(type.Name);
            }
        }

        public void RunTestForOneClass(Type type)
        {
            var instance = Activator.CreateInstance(type);

            MethodInfo[] methods = type
                .GetMethods(BindingFlags.Public | BindingFlags.Instance);

            foreach (MethodInfo method in methods)
            {
                if (method.IsDefined(typeof(TestAttribute), inherit: true))
                {
                    this._testResult.DiscoveredTests++;

                    try
                    {
                        method.Invoke(instance, null!);
                        this._testResult.PassedTests++;
                        Console.WriteLine($"PASSED: {method.Name}");
                    }
                    catch (Exception e)
                    {
                        this._testResult.FailedTests++;
                        Console.WriteLine($"FAILED: {method.Name} - {e.Message}");
                    }
                }
            }
        }

        public void RunAllTests(Assembly assembly)
        {
            Type[] types = assembly
                .GetTypes()
                .Where(t => t.IsClass)
                .ToArray();

            foreach (Type type in types)
            {
                bool hasTests = type
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Any(m => m.IsDefined(typeof(TestAttribute), inherit: true));

                if (hasTests)
                    RunTestForOneClass(type);
            }
            Console.WriteLine($"Discovered tests: {this._testResult.DiscoveredTests}");
            Console.WriteLine($"Passed tests: {this._testResult.PassedTests}");
            Console.WriteLine($"Failed tests: {this._testResult.FailedTests}");
        } 
    }
}