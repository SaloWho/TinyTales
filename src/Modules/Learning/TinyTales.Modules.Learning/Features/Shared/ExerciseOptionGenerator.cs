using System.Text.Json;

namespace TinyTales.Modules.Learning.Features.Shared;

internal static class ExerciseOptionGenerator
{
    public static string CreateOptionsJson(int correctAnswer, int minimum, int maximum)
    {
        var options = new HashSet<int> { correctAnswer };

        var candidates = Enumerable.Range(minimum, maximum - minimum + 1)
            .OrderBy(value => Math.Abs(value - correctAnswer))
            .ThenBy(_ => Random.Shared.Next())
            .ToArray();

        foreach (var candidate in candidates)
        {
            options.Add(candidate);

            if (options.Count == 4)
            {
                break;
            }
        }

        return JsonSerializer.Serialize(options.OrderBy(_ => Random.Shared.Next()).ToArray());
    }
}
