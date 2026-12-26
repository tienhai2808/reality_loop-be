using Domain.Common;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.ReadingPractice;
using Domain.Reading;

namespace Domain.LearningProgress;

public sealed class ReadingPassageProgress : Entity
{
    private ReadingPassageProgress()
    {
    }

    public long LearningProfileId { get; private init; }
    public long ReadingPassageId { get; private init; }
    public long LanguageId { get; private init; }
    public string TargetLanguage { get; private init; } = null!;
    public long CompletedSessionCount { get; private set; }
    public long AnsweredQuestionCount { get; private set; }
    public long CorrectAnswerCount { get; private set; }
    public DateTimeOffset? LastPracticedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public long IncorrectAnswerCount => AnsweredQuestionCount - CorrectAnswerCount;

    public static ReadingPassageProgress Create(long id, LearningProfile profile, ReadingPassage passage, Language language, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ReadingPracticeScope.Validate(profile, passage, language, now);
        var timestamp = now.ToUniversalTime();
        return new ReadingPassageProgress
        {
            Id = id,
            LearningProfileId = profile.Id,
            ReadingPassageId = passage.Id,
            LanguageId = language.Id,
            TargetLanguage = profile.TargetLanguage,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    // Persist this aggregate and the session receipt in the same transaction.
    public bool RecordCompletedSession(ReadingPracticeSession session, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (session.LearningProfileId != LearningProfileId || session.ReadingPassageId != ReadingPassageId ||
            session.LanguageId != LanguageId || session.TargetLanguage != TargetLanguage)
            throw new ArgumentException("The completed session must belong to this profile and passage.", nameof(session));
        if (now < UpdatedAt || now < session.UpdatedAt)
            throw new ArgumentException("Recording time cannot precede the progress or session update.", nameof(now));
        if (session.Status != ReadingPracticeSessionStatus.Completed)
            throw new InvalidOperationException("Only completed sessions contribute to progress.");
        if (session.ProgressRecordedAt is not null) return false;
        var result = session.CompletedResult();
        var completed = checked(CompletedSessionCount + 1);
        var answered = checked(AnsweredQuestionCount + result.Answered);
        var correct = checked(CorrectAnswerCount + result.Correct);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        var lastPracticed = LastPracticedAt is { } previous && previous > session.EndedAt!.Value ? previous : session.EndedAt!.Value;
        // The session checks its own version overflow before either aggregate's progress fields change.
        session.RecordProgress(change.UpdatedAt);
        CompletedSessionCount = completed;
        AnsweredQuestionCount = answered;
        CorrectAnswerCount = correct;
        LastPracticedAt = lastPracticed;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
        return true;
    }
}
