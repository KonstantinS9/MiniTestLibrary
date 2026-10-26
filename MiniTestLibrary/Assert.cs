
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestLibrary;

public static class Assert
{
    public static void AreEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new AssertionException(
                $"Expected: \"{expected?.ToString() ?? "null"}\", Actual: \"{actual?.ToString() ?? "null"}\"");
    }

    public static void IsTrue(bool condition)
    {
        if (!condition)
            throw new AssertionException("Expected condition to be true, but it was false.");
    }

    public static void IsFalse(bool condition)
    {
        if (condition)
            throw new AssertionException("Expected condition to be false, but it was true.");
    }
}