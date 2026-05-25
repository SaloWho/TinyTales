using TinyTales.Modules.Learning.Features.Shared;
using TinyTales.Shared.Abstractions.Messaging;

namespace TinyTales.Modules.Learning.Features.GetActivityBySlug;

public sealed record GetActivityBySlugQuery(string Slug) : IQuery<LearningActivityDetailsResponse>;
