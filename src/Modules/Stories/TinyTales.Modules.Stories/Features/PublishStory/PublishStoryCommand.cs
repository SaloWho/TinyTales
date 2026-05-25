using TinyTales.Modules.Stories.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Stories.Features.PublishStory;

public sealed record PublishStoryCommand(Guid StoryId) : ICommand<StoryDetailsResponse>;
