
using MiniTestLibrary.Attributes;

namespace MiniTestLibrary.Demo.Tests;

public class CalculatorTests
{
    [Test]
    public void Addition_ShouldWork()
    {
        Console.WriteLine("My first test!");
    }

    [Test]
    public void Subtraction_ShouldWork()
    {
        Console.WriteLine("My first test!");
    }

    public void ThisIs_NotATest()
    {
        Console.WriteLine("This shouldn run as a test!");
    }
}