
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestLibrary;

public static class Assert
{
    public static void AreEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new AssertionException($"Expected: {expected}, Actual: {actual}");
    }
}