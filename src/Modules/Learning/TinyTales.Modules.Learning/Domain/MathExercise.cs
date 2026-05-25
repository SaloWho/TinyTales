using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Learning.Domain;

public sealed class MathExercise : Entity
{
    private MathExercise()
    {
    }

    private MathExercise(
        Guid activityId,
        string questionText,
        int leftNumber,
        int rightNumber,
        ExerciseOperator @operator,
        int correctAnswer,
        string optionsJson,
        string? illustrationUrl)
        : base(Guid.NewGuid())
    {
        ActivityId = activityId;
        QuestionText = questionText.Trim();
        LeftNumber = leftNumber;
        RightNumber = rightNumber;
        Operator = @operator;
        CorrectAnswer = correctAnswer;
        OptionsJson = optionsJson;
        IllustrationUrl = string.IsNullOrWhiteSpace(illustrationUrl) ? null : illustrationUrl.Trim();
    }

    public Guid ActivityId { get; private set; }

    public string QuestionText { get; private set; } = string.Empty;

    public int LeftNumber { get; private set; }

    public int RightNumber { get; private set; }

    public ExerciseOperator Operator { get; private set; }

    public int CorrectAnswer { get; private set; }

    public string OptionsJson { get; private set; } = "[]";

    public string? IllustrationUrl { get; private set; }

    public LearningActivity Activity { get; private set; } = null!;

    public static MathExercise Create(
        Guid activityId,
        string questionText,
        int leftNumber,
        int rightNumber,
        ExerciseOperator @operator,
        int correctAnswer,
        string optionsJson,
        string? illustrationUrl)
    {
        return new MathExercise(
            activityId,
            questionText,
            leftNumber,
            rightNumber,
            @operator,
            correctAnswer,
            optionsJson,
            illustrationUrl);
    }
}
