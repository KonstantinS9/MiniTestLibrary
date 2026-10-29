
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

    public static TException Throws<TException>(Action action)
    where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new AssertionException(
                $"Expected {typeof(TException).Name}, but got {ex.GetType().Name}.");
        }

        throw new AssertionException(
            $"Expected exception of type {typeof(TException).Name}, but no exception was thrown.");
    }

    public static void Contains<T>(IEnumerable<T> collection, T expected)
    {
        IsCollectionNull(collection);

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
            throw new AssertionException($"Expected collection to contain \"{expected}\", but it did not.");
    }

    public static void DoesNotContain<T>(IEnumerable<T> collection, T expected)
    {
        IsCollectionNull(collection);

        foreach (T element in collection)
        {
            if (EqualityComparer<T>.Default.Equals(expected, element))
            {
                throw new AssertionException($"Expected collection to not contain \"{expected}\", but it did.");
            }
        }
    }

    public static void Single<T>(IEnumerable<T> collection)
    {
        IsCollectionNull(collection);

        int count = 0;

        foreach (T element in collection)
        {
            count++;

            if (count > 1)
            {
                throw new AssertionException(
                    "The collection was expected to contain one element but it did not.");
            }
        }

        if (count == 0)
        {
            throw new AssertionException(
                "The collection was expected not to be empty but it was.");
        }
    }

    public static void Empty<T>(IEnumerable<T> collection)
    {
        IsCollectionNull(collection);

        if (collection.Any())
            throw new AssertionException("The collection was expected to be empty but it was not.");
    }

    public static void NotEmpty<T>(IEnumerable<T> collection)
    {
        IsCollectionNull(collection);

        if (!collection.Any())
            throw new AssertionException("The collection was expected to not be empty but it was.");
    }

    public static void InRange<T>(T actual, T min, T max)
        where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
            throw new ArgumentException("Invalid parameters!");

        if (actual.CompareTo(min) < 0 || actual.CompareTo(max) > 0)
            throw new AssertionException($"\"{actual}\" was expected to be in range \"{min}\" - \"{max}\"");
    }

    public static void ThrowsExactly<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            if (ex.GetType() == typeof(TException))
                return;

            throw new AssertionException($"Expected {typeof(TException).Name}, but got {ex.GetType().Name}.");
        }

        throw new
            AssertionException($"Expected {typeof(TException).Name}, but no exception was thrown.");
    }

    public static void All<T>(IEnumerable<T> collection, Action<T> assertion)
    {
        IsCollectionNull(collection);

        if (assertion is null)
        {
            throw new ArgumentNullException(nameof(assertion));
        }
        foreach (T element in collection)
        {
            assertion(element);
        }
    }
    
    public static void DoesNotThrow(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        try
        {
            action();
        }
        catch (Exception ex)
        {
            throw new AssertionException($"Expected no exception, but got {ex.GetType().Name}.");
        }
    }

    public static void Fail()
    {
        Fail(null!);
    }

    public static void Fail(string message)
    {
        if (!string.IsNullOrEmpty(message))
            throw new AssertionException(message!);

        throw new AssertionException("The test failed!");
    }

    public static void Collection<T>(IEnumerable<T> collection, IEnumerable<Action<T>> assertions)
    {
        IsCollectionNull(collection);
        IsCollectionNull(assertions);

        IEnumerator<T> collectionEnumerator = collection.GetEnumerator();
        IEnumerator<Action<T>> assertionsEnumerator = assertions.GetEnumerator();

        while (true)
        {
            bool hasElement = collectionEnumerator.MoveNext();
            bool hasAssertion = assertionsEnumerator.MoveNext();

            if (!hasElement && !hasAssertion)
                break;

            if (hasElement != hasAssertion)
                throw new AssertionException("Both collections were expected to have equal element counts.");

            Action<T> currentAssertion = assertionsEnumerator.Current;
            T currentElement = collectionEnumerator.Current;

            currentAssertion(currentElement);
        }
    }

    private static void IsCollectionNull<T>(IEnumerable<T> collection)
    {
        if (collection is null)
            throw new AssertionException("The collection was not be null.");
    }
}