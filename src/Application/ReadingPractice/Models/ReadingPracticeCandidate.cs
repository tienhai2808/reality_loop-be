using Domain.Reading;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeCandidate(ReadingQuestion Question, ReadingQuestionTranslation Translation);
