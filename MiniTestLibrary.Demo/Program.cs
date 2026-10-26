
using MiniTestLibrary;
using System.Reflection;

Assembly assembly = Assembly.GetExecutingAssembly();

TestRunner testRunner = new TestRunner();
testRunner.RunAllTests(assembly);