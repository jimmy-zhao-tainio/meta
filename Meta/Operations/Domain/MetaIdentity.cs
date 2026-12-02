namespace Meta.Operations.Domain;

public static class MetaIdentity
{
    public static StringComparer Comparer { get; } =
        StringComparer.OrdinalIgnoreCase;

    public static bool IsValid(string? value)
    {
        return TryValidate(value, out _);
    }

    public static bool TryValidate(string? value, out string error)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            error = "Identity is required.";
            return false;
        }

        if (!string.Equals(value, value.Trim(), StringComparison.Ordinal))
        {
            error = "Identity cannot contain leading or trailing whitespace.";
            return false;
        }

        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (char.IsSurrogatePair(value, index))
            {
                index++;
                continue;
            }

            if (char.IsControl(character) || char.IsSurrogate(character) ||
                character is '\ufffe' or '\uffff')
            {
                error = "Identity contains a control character or invalid Unicode text.";
                return false;
            }
        }

        error = string.Empty;
        return true;
    }

    public static string Require(string? value, string description)
    {
        if (!TryValidate(value, out var error))
        {
            throw new InvalidOperationException($"{description} {error}");
        }

        return value!;
    }
}
