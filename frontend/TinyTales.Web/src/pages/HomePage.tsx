import { Link } from 'react-router-dom';
import { useContent } from '../content/ContentContext';
import { gameCards, learningActivities } from '../data/mockData';

export function HomePage() {
  const { stories } = useContent();

  return (
    <>
      <section className="homeHero">
        <div className="heroCopy">
          <p className="eyebrow">Stories, games, and learning</p>
          <h1>TinyTales</h1>
          <p>
            A calm, colorful place where children can read short illustrated stories,
            practice simple math, and play small browser games.
          </p>
          <div className="heroActions">
            <Link className="primaryButton" to="/stories">Read stories</Link>
            <Link className="secondaryButton" to="/games">Play games</Link>
          </div>
        </div>
        <div className="heroScene" aria-label="TinyTales activity preview">
          <div className="storybook">
            <span>Once upon a number...</span>
            <strong>2 + 3 = 5</strong>
          </div>
          <div className="shapeStack">
            <span className="shapeCircle" />
            <span className="shapeSquare" />
            <span className="shapeTriangle" />
          </div>
        </div>
      </section>

      <section className="contentBand">
        <div className="sectionTitle">
          <h2>Pick a tiny adventure</h2>
          <p>Mock content for now. Backend API wiring comes later.</p>
        </div>
        <div className="featureGrid">
          <Link className="featureTile" to="/stories">
            <strong>{stories.length} stories</strong>
            <span>Gentle illustrated reads</span>
          </Link>
          <Link className="featureTile" to="/games">
            <strong>{gameCards.length} games</strong>
            <span>Drawing, shapes, and math</span>
          </Link>
          <Link className="featureTile" to="/learning">
            <strong>{learningActivities.length} activities</strong>
            <span>Counting and number practice</span>
          </Link>
        </div>
      </section>
    </>
  );
}
