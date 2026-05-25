using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Stories.Features.UnpublishStory;

public sealed record UnpublishStoryCommand(Guid StoryId) : ICommand<StoryDetailsResponse>;
