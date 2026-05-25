import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';
import { gameCards } from '../data/mockData';

export function GamesPage() {
  return (
    <>
      <PageHeader
        eyebrow="Play corner"
        title="Small browser games"
        description="Quick, friendly games designed for short play sessions."
      />

      <section className="cardGrid">
        {gameCards.map((game) => (
          <Link className={`gameCard ${game.accent}`} key={game.path} to={game.path}>
            <span className="gameIcon">{game.title.slice(0, 1)}</span>
            <h2>{game.title}</h2>
            <p>{game.description}</p>
          </Link>
        ))}
      </section>
    </>
  );
}
