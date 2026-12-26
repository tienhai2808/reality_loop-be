namespace Application.Curriculum.Models;

public sealed record LearningActivitySourceDto(string Code, string? RelatedCode, string NativeTitle, string Title,
    string? TranslationLocale, bool IsTranslationFallback, long Version, long? RelatedVersion,
    string? TemplateId, int? TemplateRevision, long? TemplateVersion);
