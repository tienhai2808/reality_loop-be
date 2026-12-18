using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.ListeningPractice.Models;
using Application.LearningProgress.Models;
using Domain.LearningTopics;
using Domain.Vocabulary;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ListeningPractice.Tests;

internal static class EligibilityChecks
{
    public static async Task RunAsync(IServiceProvider services, HttpClient client)
    {
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
        const string root = "/api/v1/learning-profiles/7002/listening-practice";
        const string progressRoot = "/api/v1/learning-profiles/7002/listening-topic-progress";
        var topics = new Dictionary<string, long>();
        await using (var scope = services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var language = await db.Languages.SingleAsync(row => row.Code == "de");
            var now = services.GetRequiredService<TestClock>().GetUtcNow();
            long nextId = 9700000000;
            foreach (var code in new[] { "listen-no-audio", "listen-same-audio", "listen-same-sound", "listen-alias-overlap", "listen-mixed-pool" })
            {
                var topic = LearningTopic.Create(nextId++, language.Id, code, code, true, 99, now);
                topics[code] = topic.Id;
                db.LearningTopics.Add(topic);
                for (var index = 0; index < 5; index++)
                {
                    var reading = code == "listen-same-sound" ? "same-spoken-form" : "sound-" + index;
                    var audio = code == "listen-no-audio" ? null : code == "listen-same-audio"
                        ? "https://audio.test.invalid/same.mp3" : "https://audio.test.invalid/edge-" + nextId + ".mp3";
                    var word = VocabularyEntry.Create(nextId++, language.Id, "edge-" + nextId, "Term " + index, reading, audio, true, index, now);
                    db.VocabularyEntries.Add(word);
                    db.LearningTopicItems.Add(LearningTopicItem.Create(nextId++, topic, word, "Written " + index,
                        code == "listen-alias-overlap" ? ["shared-spoken-alias"] : [], index, now));
                }
                if (code == "listen-mixed-pool")
                {
                    // This source overlaps every other sound, but the other five are mutually distinguishable.
                    var ambiguous = VocabularyEntry.Create(nextId++, language.Id, "ambiguous-" + nextId, "Ambiguous", "sound-0",
                        "https://audio.test.invalid/ambiguous.mp3", true, 99, now);
                    db.VocabularyEntries.Add(ambiguous);
                    db.LearningTopicItems.Add(LearningTopicItem.Create(nextId++, topic, ambiguous, "Ambiguous written form",
                        ["sound-1", "sound-2", "sound-3", "sound-4"], 99, now));
                }
            }
            await db.SaveChangesAsync();
        }
        async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            request.Headers.Authorization = new("Bearer", "listening-practice-test-a");
            if (body != null) request.Content = JsonContent.Create(body);
            var response = await client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            Check.That((int)response.StatusCode == status, $"Eligibility HTTP {method} {path}: expected {status}, got {(int)response.StatusCode}: {content}");
            return response;
        }
        ListeningPracticeOptionsDto options;
        using (var response = await Send("GET", root + "/options")) options = (await response.Content.ReadFromJsonAsync<ListeningPracticeOptionsDto>(json))!;
        foreach (var code in topics.Keys.Where(code => code != "listen-mixed-pool"))
        {
            var option = options.Topics.Single(topic => topic.Code == code);
            Check.That(option.AvailableQuestionCount == 0 && !option.CanStart, "No audio, reused audio, identical sounds and overlapping aliases cannot issue ambiguous questions.");
            using (await Send("POST", root + "/sessions", new { requestId = Guid.NewGuid(), topicCode = code, questionCount = 5 }, 400)) { }
            using var response = await Send("GET", progressRoot + "/" + topics[code]);
            var progress = (await response.Content.ReadFromJsonAsync<ListeningTopicProgressDto>(json))!;
            Check.That(!progress.IsAvailable && progress.AvailableQuestionCount == option.AvailableQuestionCount, "Progress and options use identical listening readiness rules.");
        }
        var mixed = options.Topics.Single(topic => topic.Code == "listen-mixed-pool");
        Check.That(mixed.AvailableQuestionCount == 5 && mixed.CanStart, "Availability counts eligible sources before sampling, not all six catalog rows.");
        using (var response = await Send("POST", root + "/sessions", new { requestId = Guid.NewGuid(), topicCode = mixed.Code, questionCount = 5 }, 201))
        {
            var session = (await response.Content.ReadFromJsonAsync<ListeningPracticeSessionDto>(json))!;
            Check.That(session.Items.Count == 5 && session.Items.All(item => !item.Options.Contains("Ambiguous written form") && item.Options.All(choice => choice.StartsWith("Written "))),
                "Sampling excludes a source indistinguishable from every other word and excludes aliases in both directions.");
        }
        using (await Send("POST", root + "/sessions", new { requestId = Guid.NewGuid(), topicCode = mixed.Code, questionCount = 6 }, 400)) { }
    }
}
