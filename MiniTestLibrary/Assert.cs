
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

    public static void IsNull<T>(T value)
    {
        if (value is not null)
            throw new AssertionException($"{value} was expected to be null!");
    }

    public static void IsNotNull<T>(T value)
    {
        if (value is null)
            throw new AssertionException("Value was expected to be not null!");
    }

    public static void Throws<TException>(Action action) 
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        catch (Exception ex)
        {
            throw new 
                AssertionException($"Expected {typeof(TException).Name}, but got {ex.GetType().Name}.");
        }

        throw new 
            AssertionException($"Expected {typeof(TException).Name}, but no exception was thrown.");
    }

    public static void Contains<T>(IEnumerable<T> collection, T expected)
    {
        if (collection is null)
            throw new AssertionException("Collection was expected to be not null!");

        bool contains = false;
        foreach (T element in collection)
        {
            if (EqualityComparer<T>.Default.Equals(expected, element))
            {
                contains = true;
                break;
            }
        }

        if (!contains)
            throw new AssertionException("No such element was found!");
    }
}