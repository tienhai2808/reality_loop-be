namespace Infrastructure.Persistence.Configurations;

internal static class ListeningPracticeConstraints
{
    internal const string Locale = "^[a-z]{2,8}(-[a-z0-9]{1,8})*$";

    internal static string ArrayShape(string column, int min, int max) =>
        $"CASE WHEN cardinality({column}) = 0 THEN {(min == 0 ? "TRUE" : "FALSE")} " +
        $"WHEN array_ndims({column}) = 1 AND array_lower({column}, 1) = 1 THEN " +
        $"cardinality({column}) BETWEEN {min} AND {max} AND array_position({column}, NULL) IS NULL ELSE FALSE END";

    internal static string ArrayText(string column, int max) => string.Join(" AND ", Enumerable.Range(1, max)
        .Select(index => $"(cardinality({column}) < {index} OR {column}[{index}] ~ '[^[:space:]]')"));

    internal static string ArrayDistinct(string column, int max) => string.Join(" AND ", Enumerable.Range(1, max)
        .SelectMany(left => Enumerable.Range(left + 1, max - left)
            .Select(right => $"(cardinality({column}) < {right} OR lower({column}[{left}]) <> lower({column}[{right}]))")));

    // HTTPS URL shape at rest; Domain also validates with Uri, credentials and fragment rules.
    internal const string AudioUrl = "audio_url ~ '^https://[^/?#[:space:]@]+([/?][^#[:space:]]*)?$' AND position(chr(92) in audio_url) = 0 AND audio_url !~ '[[:cntrl:]]'";
}
