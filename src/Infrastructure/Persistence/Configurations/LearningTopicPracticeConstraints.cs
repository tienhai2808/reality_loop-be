using Domain.LearningTopics;
using Domain.LearningTopicPractice;

namespace Infrastructure.Persistence.Configurations;

internal static class LearningTopicPracticeConstraints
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

    private static string Accepted(string option) => "COALESCE((" + string.Join(" OR ",
        new[] { $"lower({option}) = lower(expected_answer)" }.Concat(Enumerable.Range(1, LearningTopicItem.MaxAlternativeAnswers)
            .Select(index => $"lower({option}) = lower(accepted_answers[{index}])"))) + "), FALSE)";

    internal static string CorrectReading => Accepted("options[correct_option_index + 1]");
    internal static string OneCorrectOption => string.Join(" + ", Enumerable.Range(1, LearningTopicPracticeQuestion.MaxOptions)
        .Select(index => $"(CASE WHEN cardinality(options) >= {index} AND {Accepted($"options[{index}]")} THEN 1 ELSE 0 END)")) + " = 1";
}
