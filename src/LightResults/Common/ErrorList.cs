using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace LightResults.Common;

internal static class ErrorList
{
    public static IReadOnlyList<IError> CreateSnapshot(ReadOnlySpan<IError> errors)
    {
        if (errors.IsEmpty)
            return Error.EmptyErrorList;

        if (errors.Length == 1)
            return new SingleItemErrorList(errors[0]);

        var snapshot = errors.ToArray();
        return ValidateSnapshot(snapshot);
    }

    public static IReadOnlyList<IError> CreateSnapshot(IEnumerable<IError> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        int count;
        if (errors is IReadOnlyCollection<IError> readOnlyCollection)
        {
            count = readOnlyCollection.Count;
        }
        else if (errors is ICollection<IError> collection)
        {
            count = collection.Count;
        }
        else
        {
            var materialized = errors.ToArray();
            if (materialized.Length < 2)
                return CreateSnapshot(materialized.AsSpan());

            return ValidateSnapshot(materialized);
        }

        if (count == 0)
            return Error.EmptyErrorList;

        if (count == 1)
        {
            if (errors is IReadOnlyList<IError> list)
                return new SingleItemErrorList(list[0]);

            using var enumerator = errors.GetEnumerator();
            enumerator.MoveNext();
            return new SingleItemErrorList(enumerator.Current);
        }

        var snapshot = new IError[count];
        if (errors is ICollection<IError> source)
        {
            source.CopyTo(snapshot, 0);
        }
        else if (errors is IReadOnlyList<IError> sourceList)
        {
            for (var index = 0; index < count; index++)
                snapshot[index] = sourceList[index];
        }
        else
        {
            var index = 0;
            foreach (var error in errors)
                snapshot[index++] = error;
        }

        return ValidateSnapshot(snapshot);
    }

    private static ImmutableArray<IError> ValidateSnapshot(IError[] errors)
    {
        // Validate the copy so a mutable source cannot change an entry between validation and storage.
        for (var index = 0; index < errors.Length; index++)
        {
            if (errors[index] is null)
                throw new ArgumentException("An error collection cannot contain null entries.", nameof(errors));
        }

        return ImmutableCollectionsMarshal.AsImmutableArray(errors);
    }

    public static bool TryGetError<TError>(IReadOnlyList<IError> errors, [MaybeNullWhen(false)] out TError error)
        where TError : IError
    {
        if (errors is SingleItemErrorList single)
        {
            if (single[0] is TError match)
            {
                error = match;
                return true;
            }

            error = default;
            return false;
        }

        var count = errors.Count;
        // Preserve the historical Error.Empty fallback only for an explicitly empty failure.
        if (count == 0 && typeof(TError) == typeof(Error))
        {
            error = (TError)Error.Empty;
            return true;
        }

        for (var index = 0; index < count; index++)
        {
            if (errors[index] is TError match)
            {
                error = match;
                return true;
            }
        }

        error = default;
        return false;
    }
}
