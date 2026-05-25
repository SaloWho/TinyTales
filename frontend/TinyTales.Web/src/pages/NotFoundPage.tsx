import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <section className="pageHeader">
      <p className="eyebrow">404</p>
      <h1>That page is not here.</h1>
      <p>Try the homepage, stories, games, or learning activities.</p>
      <Link className="primaryButton" to="/">Go home</Link>
    </section>
  );
}
