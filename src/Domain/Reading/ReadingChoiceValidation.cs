using Domain.Common;

namespace Domain.Reading;

internal static class ReadingChoiceValidation
{
    internal static string[] Options(IReadOnlyList<string> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.Count is < ReadingQuestion.MinOptions or > ReadingQuestion.MaxOptions)
            throw new ArgumentException($"Reading questions require {ReadingQuestion.MinOptions} to {ReadingQuestion.MaxOptions} options.", nameof(options));
        var choices = options.Select(option => FoundationContentValidation.RequiredText(option, ReadingQuestion.OptionMaxLength, nameof(options))).ToArray();
        // Written case may carry meaning in the target language, as with German nouns/pronouns.
        if (choices.Distinct(StringComparer.Ordinal).Count() != choices.Length)
            throw new ArgumentException("Options must be distinct after text normalization.", nameof(options));
        return choices;
    }
}
