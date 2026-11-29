namespace LangSaver.Application.Interfaces;

public interface ITranslatorService
{
    Task<TranslatorResult> TranslateAsync (
        string text,
        string fromLanguage,
        string toLanguage
    );
}

public record TranslatorResult(string TranslatedText, string DetectedLanguage);
