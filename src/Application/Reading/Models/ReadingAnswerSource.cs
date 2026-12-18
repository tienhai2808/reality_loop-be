namespace Application.Reading.Models;

public sealed record ReadingAnswerSource(Domain.Reading.ReadingQuestion Question, Domain.Reading.ReadingQuestionTranslation? Translation);
