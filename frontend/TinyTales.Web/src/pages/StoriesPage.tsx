import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';
import { useContent } from '../content/ContentContext';

export function StoriesPage() {
  const { stories } = useContent();

  return (
    <>
      <PageHeader
        eyebrow="Story shelf"
        title="Illustrated short stories"
        description="Choose a friendly story and turn the pages at your own pace."
      />

      <section className="cardGrid storyGrid">
        {stories.map((story) => (
          <article className="storyCard" key={story.slug}>
            <img src={story.coverImageUrl} alt="" />
            <div>
              <p className="metadata">{story.ageRange} years · {story.minutes} min · {story.readingLevel}</p>
              <h2>{story.title}</h2>
              <p>{story.description}</p>
              <div className="tagRow">
                {story.tags.map((tag) => <span key={tag}>{tag}</span>)}
              </div>
              <Link className="textButton" to={`/stories/${story.slug}`}>Open story</Link>
            </div>
          </article>
        ))}
      </section>
    </>
  );
}
