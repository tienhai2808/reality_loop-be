using Domain.Curriculum;
using Domain.LearningLessons;
using Infrastructure.Persistence.Entities;
using Domain.Users;
using Domain.AI;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.LearningTopics;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.WritingSystemPractice;
using Domain.Languages;
using Domain.WritingSystems;
using Domain.Pronunciation;
using Domain.Vocabulary;
using Domain.Grammar;
using Domain.GrammarPractice;
using Domain.VocabularyLearning;
using Domain.Handwriting;
using Domain.Reading;
using Domain.ReadingPractice;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<OAuthAccount> OAuthAccounts => Set<OAuthAccount>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AiConnection> AiConnections => Set<AiConnection>();
    public DbSet<AiConnectionCreation> AiConnectionCreations => Set<AiConnectionCreation>();
    public DbSet<LearningProfile> LearningProfiles => Set<LearningProfile>();
    public DbSet<LearningProfileSelection> LearningProfileSelections => Set<LearningProfileSelection>();

    public DbSet<LearningLessonSession> LearningLessonSessions => Set<LearningLessonSession>();
    public DbSet<LearningLessonSessionItem> LearningLessonSessionItems => Set<LearningLessonSessionItem>();
    public DbSet<LearningLessonProgress> LearningLessonProgress => Set<LearningLessonProgress>();

    public DbSet<LearningCourse> LearningCourses => Set<LearningCourse>();
    public DbSet<LearningCourseTranslation> LearningCourseTranslations => Set<LearningCourseTranslation>();
    public DbSet<LearningUnit> LearningUnits => Set<LearningUnit>();
    public DbSet<LearningUnitTranslation> LearningUnitTranslations => Set<LearningUnitTranslation>();
    public DbSet<LearningLesson> LearningLessons => Set<LearningLesson>();
    public DbSet<LearningLessonTranslation> LearningLessonTranslations => Set<LearningLessonTranslation>();
    public DbSet<LearningLessonActivity> LearningLessonActivities => Set<LearningLessonActivity>();

    public DbSet<Language> Languages => Set<Language>();
    public DbSet<LanguageTranslation> LanguageTranslations => Set<LanguageTranslation>();
    public DbSet<LearningTopicPracticeSession> LearningTopicPracticeSessions => Set<LearningTopicPracticeSession>();
    public DbSet<LearningTopicPracticeSessionItem> LearningTopicPracticeSessionItems => Set<LearningTopicPracticeSessionItem>();
    public DbSet<LearningTopicProgress> LearningTopicProgress => Set<LearningTopicProgress>();
    public DbSet<ListeningPracticeSession> ListeningPracticeSessions => Set<ListeningPracticeSession>();
    public DbSet<ListeningPracticeSessionItem> ListeningPracticeSessionItems => Set<ListeningPracticeSessionItem>();
    public DbSet<ListeningTopicProgress> ListeningTopicProgress => Set<ListeningTopicProgress>();

    public DbSet<LearningTopic> LearningTopics => Set<LearningTopic>();
    public DbSet<LearningTopicTranslation> LearningTopicTranslations => Set<LearningTopicTranslation>();
    public DbSet<LearningTopicItem> LearningTopicItems => Set<LearningTopicItem>();
    public DbSet<LearningTopicRule> LearningTopicRules => Set<LearningTopicRule>();
    public DbSet<WritingSystem> WritingSystems => Set<WritingSystem>();
    public DbSet<WritingSystemTranslation> WritingSystemTranslations => Set<WritingSystemTranslation>();
    public DbSet<WritingSystemItem> WritingSystemItems => Set<WritingSystemItem>();
    public DbSet<WritingSystemItemReading> WritingSystemItemReadings => Set<WritingSystemItemReading>();
    public DbSet<WritingSystemItemProgress> WritingSystemItemProgress => Set<WritingSystemItemProgress>();
    public DbSet<WritingSystemPracticeSession> WritingSystemPracticeSessions => Set<WritingSystemPracticeSession>();
    public DbSet<WritingSystemPracticeSessionItem> WritingSystemPracticeSessionItems => Set<WritingSystemPracticeSessionItem>();
    public DbSet<PronunciationRule> PronunciationRules => Set<PronunciationRule>();
    public DbSet<PronunciationRuleTranslation> PronunciationRuleTranslations => Set<PronunciationRuleTranslation>();
    public DbSet<PronunciationExample> PronunciationExamples => Set<PronunciationExample>();
    public DbSet<VocabularyEntry> VocabularyEntries => Set<VocabularyEntry>();
    public DbSet<VocabularySense> VocabularySenses => Set<VocabularySense>();
    public DbSet<VocabularySenseTranslation> VocabularySenseTranslations => Set<VocabularySenseTranslation>();
    public DbSet<HandwritingTemplate> HandwritingTemplates => Set<HandwritingTemplate>();
    public DbSet<HandwritingPracticeAttempt> HandwritingPracticeAttempts => Set<HandwritingPracticeAttempt>();
    public DbSet<HandwritingPracticeCharacter> HandwritingPracticeCharacters => Set<HandwritingPracticeCharacter>();

    public DbSet<VocabularyLearningProgress> VocabularyLearningProgress => Set<VocabularyLearningProgress>();
    public DbSet<VocabularyReview> VocabularyReviews => Set<VocabularyReview>();

    public DbSet<ReadingPracticeSession> ReadingPracticeSessions => Set<ReadingPracticeSession>();
    public DbSet<ReadingPracticeSessionItem> ReadingPracticeSessionItems => Set<ReadingPracticeSessionItem>();
    public DbSet<ReadingPassageProgress> ReadingPassageProgress => Set<ReadingPassageProgress>();

    public DbSet<ReadingPassage> ReadingPassages => Set<ReadingPassage>();
    public DbSet<ReadingPassageTranslation> ReadingPassageTranslations => Set<ReadingPassageTranslation>();
    public DbSet<ReadingQuestion> ReadingQuestions => Set<ReadingQuestion>();
    public DbSet<ReadingQuestionTranslation> ReadingQuestionTranslations => Set<ReadingQuestionTranslation>();

    public DbSet<GrammarPoint> GrammarPoints => Set<GrammarPoint>();
    public DbSet<GrammarPointTranslation> GrammarPointTranslations => Set<GrammarPointTranslation>();

    public DbSet<GrammarPointProgress> GrammarPointProgress => Set<GrammarPointProgress>();

    public DbSet<GrammarExercise> GrammarExercises => Set<GrammarExercise>();
    public DbSet<GrammarExerciseTranslation> GrammarExerciseTranslations => Set<GrammarExerciseTranslation>();
    public DbSet<GrammarPracticeSession> GrammarPracticeSessions => Set<GrammarPracticeSession>();
    public DbSet<GrammarPracticeSessionItem> GrammarPracticeSessionItems => Set<GrammarPracticeSessionItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
