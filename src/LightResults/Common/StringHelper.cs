using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace LightResults.Common;

internal static class StringHelper
{
    internal const string ResultSuccessString = "Result { IsSuccess = True }";
    internal const string ResultFailureString = "Result { IsSuccess = False }";

    private const string PreResultStr = "Result { IsSuccess = ";
    private const string SuccessResultStr = "True";
    private const string FailureResultStr = "False";
    private const string PreValueStr = ", Value = ";
    private const string ResultValuePrefix = PreResultStr + SuccessResultStr + PreValueStr;
    private const string CharStr = "'";
    private const string StringStr = "\"";
    private const string PostResultStr = " }";
    private const string PreMessageStr = " { Message = \"";
    private const string PostMessageStr = "\" }";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string GetResultValueString<T>(T value)
    {
        switch (value)
        {
            case bool booleanValue:
                return GetResultValueValueString(booleanValue ? SuccessResultStr : FailureResultStr);
            case sbyte sbyteValue:
                return GetResultIntegerString(sbyteValue);
            case byte byteValue:
                return GetResultIntegerString(byteValue);
            case short shortValue:
                return GetResultIntegerString(shortValue);
            case ushort uShortValue:
                return GetResultIntegerString(uShortValue);
            case int intValue:
                return GetResultIntegerString(intValue);
            case uint uintValue:
                return GetResultIntegerString(uintValue);
            case long longValue:
                return GetResultIntegerString(longValue);
            case ulong ulongValue:
                return GetResultIntegerString(ulongValue);
            case Int128 int128Value:
                return GetResultFormattableValueString(int128Value);
            case UInt128 uint128Value:
                return GetResultFormattableValueString(uint128Value);
            case decimal decimalValue:
                return GetResultFormattableValueString(decimalValue);
            case float floatValue:
                return GetResultFormattableValueString(floatValue);
            case double doubleValue:
                return GetResultFormattableValueString(doubleValue);
            case Guid guidValue:
                return GetResultGuidString(guidValue);
            case DateTime dateTimeValue:
                return GetResultFormattableValueString(dateTimeValue, "yyyy'-'MM'-'dd'T'HH':'mm':'ssK", true);
            case DateTimeOffset dateTimeOffsetValue:
                return GetResultFormattableValueString(dateTimeOffsetValue, "yyyy'-'MM'-'dd'T'HH':'mm':'ssK", true);
            case DateOnly dateOnlyValue:
                return GetResultFormattableValueString(dateOnlyValue, "yyyy'-'MM'-'dd", true);
            case TimeOnly timeOnlyValue:
                return GetResultFormattableValueString(timeOnlyValue, "HH':'mm':'ss", true);
            case char charValue:
                return GetResultCharValueString(charValue);
            case string stringValue:
                return GetResultStringValueString(stringValue);
            case IFormattable formattableValue:
                return GetResultValueString(formattableValue);
            default:
                return ResultSuccessString;
        }
    }

    private static string GetResultIntegerString<TInteger>(TInteger value)
        where TInteger : IBinaryInteger<TInteger>
    {
        // Let the runtime reuse cached strings for small non-negative integers.
        if (value >= TInteger.Zero && value <= TInteger.CreateSaturating(byte.MaxValue))
        {
            var text = value.ToString(null, CultureInfo.InvariantCulture);
            return string.Concat(ResultValuePrefix, text, PostResultStr);
        }

        // Both Int64.MinValue (including the sign) and UInt64.MaxValue fit in 20 characters.
        Span<char> buffer = stackalloc char[ResultValuePrefix.Length + 20 + PostResultStr.Length];
        ResultValuePrefix.CopyTo(buffer);
        if (!value.TryFormat(buffer[ResultValuePrefix.Length..], out var written, default, CultureInfo.InvariantCulture))
            return GetResultFormattableValueString(value);

        var suffixStart = ResultValuePrefix.Length + written;
        PostResultStr.CopyTo(buffer[suffixStart..]);
        return new string(buffer[..(suffixStart + PostResultStr.Length)]);
    }

    private static string GetResultGuidString(Guid value)
    {
        const int guidLength = 36;
        var length = ResultValuePrefix.Length + guidLength + PostResultStr.Length;
        return string.Create(length, value, static (span, guid) =>
        {
            ResultValuePrefix.CopyTo(span);
            guid.TryFormat(span[ResultValuePrefix.Length..], out _, "D");
            PostResultStr.CopyTo(span[^PostResultStr.Length..]);
        });
    }

    private static string GetResultFormattableValueString<TValue>(TValue value, ReadOnlySpan<char> format = default, bool quoted = false)
        where TValue : ISpanFormattable
    {
        // The numeric and fixed date/time formats above fit in 64 characters.
        Span<char> buffer = stackalloc char[64];
        if (!value.TryFormat(buffer, out var charsWritten, format, CultureInfo.InvariantCulture))
        {
            var valueString = value.ToString(format.IsEmpty ? null : new string(format), CultureInfo.InvariantCulture);
            return quoted ? GetResultStringValueString(valueString) : GetResultValueValueString(valueString);
        }

        var prefix = quoted ? ResultValuePrefix + StringStr : ResultValuePrefix;
        var suffix = quoted ? "\" }" : PostResultStr;
        return string.Concat(prefix.AsSpan(), buffer[..charsWritten], suffix.AsSpan());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetResultValueString(IFormattable value)
    {
        return GetResultValueValueString(value.ToString(null, CultureInfo.InvariantCulture));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetResultCharValueString(char value)
    {
        var stringLength = PreResultStrLength
                           + SuccessResultStrLength
                           + PreValueStrLength
                           + CharStrLength
                           + 1
                           + CharStrLength
                           + PostResultStrLength;
        return string.Create(stringLength, value, GetResultValueCharSpan);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetResultStringValueString(string valueString)
    {
        var stringLength = PreResultStrLength
                           + SuccessResultStrLength
                           + PreValueStrLength
                           + StringStrLength
                           + valueString.Length
                           + StringStrLength
                           + PostResultStrLength;
        return string.Create(stringLength, valueString, GetResultValueStringSpan);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetResultValueValueString(string valueString)
    {
        var stringLength = PreResultStrLength + SuccessResultStrLength + PreValueStrLength + valueString.Length + PostResultStrLength;
        return string.Create(stringLength, valueString, GetResultValueSpan);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string GetResultErrorString(string errorMessage)
    {
        return string.Concat("Result { IsSuccess = False, Error = \"", errorMessage, "\" }");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string GetErrorString(string type, string message)
    {
        var stringLength = type.Length + PreMessageStrLength + message.Length + PostMessageStrLength;
        return string.Create(stringLength, (errorType: type, errorMessage: message), GetErrorSpan);
    }

    private const int PreResultStrLength = 21;
    private const int SuccessResultStrLength = 4;
    private const int PreValueStrLength = 10;
    private const int CharStrLength = 1;
    private const int StringStrLength = 1;
    private const int PostResultStrLength = 2;
    private const int PreMessageStrLength = 14;
    private const int PostMessageStrLength = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void GetResultValueSpan(Span<char> span, string state)
    {
        PreResultStr.AsSpan()
            .CopyTo(span);
        span = span[PreResultStrLength..];
        SuccessResultStr.AsSpan()
            .CopyTo(span);
        span = span[SuccessResultStrLength..];
        PreValueStr.AsSpan()
            .CopyTo(span);
        span = span[PreValueStrLength..];
        state
            .CopyTo(span);
        span = span[state.Length..];
        PostResultStr.AsSpan()
            .CopyTo(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void GetResultValueCharSpan(Span<char> span, char state)
    {
        PreResultStr.AsSpan()
            .CopyTo(span);
        span = span[PreResultStrLength..];
        SuccessResultStr.AsSpan()
            .CopyTo(span);
        span = span[SuccessResultStrLength..];
        PreValueStr.AsSpan()
            .CopyTo(span);
        span = span[PreValueStrLength..];
        CharStr.AsSpan()
            .CopyTo(span);
        span = span[CharStrLength..];
        span[0] = state;
        span = span[1..];
        CharStr.AsSpan()
            .CopyTo(span);
        span = span[CharStrLength..];
        PostResultStr.AsSpan()
            .CopyTo(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void GetResultValueStringSpan(Span<char> span, string state)
    {
        PreResultStr.AsSpan()
            .CopyTo(span);
        span = span[PreResultStrLength..];
        SuccessResultStr.AsSpan()
            .CopyTo(span);
        span = span[SuccessResultStrLength..];
        PreValueStr.AsSpan()
            .CopyTo(span);
        span = span[PreValueStrLength..];
        StringStr.AsSpan()
            .CopyTo(span);
        span = span[StringStrLength..];
        state.AsSpan()
            .CopyTo(span);
        span = span[state.Length..];
        StringStr.AsSpan()
            .CopyTo(span);
        span = span[StringStrLength..];
        PostResultStr.AsSpan()
            .CopyTo(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void GetErrorSpan(Span<char> span, (string errorType, string errorMessage) state)
    {
        state.errorType
            .AsSpan()
            .CopyTo(span);
        span = span[state.errorType.Length..];
        PreMessageStr.AsSpan()
            .CopyTo(span);
        span = span[PreMessageStrLength..];
        state.errorMessage
            .AsSpan()
            .CopyTo(span);
        span = span[state.errorMessage.Length..];
        PostMessageStr.AsSpan()
            .CopyTo(span);
    }
}
