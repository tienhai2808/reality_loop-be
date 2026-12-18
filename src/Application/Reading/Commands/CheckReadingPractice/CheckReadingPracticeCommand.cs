using Application.Reading.Models;

namespace Application.Reading.Commands.CheckReadingPractice;

public sealed record CheckReadingPracticeCommand(string LanguageCode, string PassageCode, long PassageVersion,
    string? Locale, IReadOnlyList<ReadingAnswerInput> Answers);
