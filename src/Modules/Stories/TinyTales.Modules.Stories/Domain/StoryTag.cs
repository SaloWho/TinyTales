using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Stories.Domain;

public sealed class StoryTag : Entity
{
    private StoryTag()
    {
    }

    public StoryTag(string name)
        : base(Guid.NewGuid())
    {
        Name = NormalizeName(name);
    }

    public string Name { get; private set; } = string.Empty;

    public static string NormalizeName(string name)
    {
        return name.Trim().ToLowerInvariant();
    }
}
