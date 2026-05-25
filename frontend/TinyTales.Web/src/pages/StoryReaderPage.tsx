import { useMemo, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useContent } from '../content/ContentContext';

export function StoryReaderPage() {
  const { slug } = useParams();
  const { stories } = useContent();
  const story = useMemo(() => stories.find((item) => item.slug === slug), [slug, stories]);
  const [pageIndex, setPageIndex] = useState(0);

  if (!story) {
    return (
      <section className="pageHeader">
        <p className="eyebrow">Story missing</p>
        <h1>We could not find that story.</h1>
        <Link className="primaryButton" to="/stories">Back to stories</Link>
      </section>
    );
  }

  const page = story.pages[pageIndex];
  const isFirst = pageIndex === 0;
  const isLast = pageIndex === story.pages.length - 1;

  return (
    <section className="readerLayout">
      <div className="readerImage">
        <img src={page.illustrationUrl} alt="" />
        <span>{page.caption}</span>
      </div>
      <article className="readerPanel">
        <Link className="backLink" to="/stories">Stories</Link>
        <p className="metadata">Page {pageIndex + 1} of {story.pages.length}</p>
        <h1>{story.title}</h1>
        <p className="storyText">{page.text}</p>
        <div className="readerControls">
          <button type="button" disabled={isFirst} onClick={() => setPageIndex((value) => value - 1)}>
            Previous
          </button>
          <button type="button" disabled={isLast} onClick={() => setPageIndex((value) => value + 1)}>
            Next
          </button>
        </div>
      </article>
    </section>
  );
}
