namespace LearningTopicPractice.Tests;

internal static class Check
{
    internal static int Count { get; private set; }
    internal static void That(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        Count++;
    }

    internal static void Throws<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (T) { Count++; return; }
        throw new InvalidOperationException(message);
    }
}
