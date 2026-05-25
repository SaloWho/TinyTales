using TinyTales.Shared.Domain;

namespace TinyTales.Modules.Stories.Domain;

public sealed class StoryIllustration : Entity
{
    private StoryIllustration()
    {
    }

    public StoryIllustration(Guid storyId, string imageUrl, string? caption, int displayOrder)
        : base(Guid.NewGuid())
    {
        StoryId = storyId;
        ImageUrl = imageUrl.Trim();
        Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();
        DisplayOrder = displayOrder;
    }

    public Guid StoryId { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public string? Caption { get; private set; }

    public int DisplayOrder { get; private set; }

    public Story Story { get; private set; } = null!;
}
