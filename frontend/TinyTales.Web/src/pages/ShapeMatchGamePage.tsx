import { useMemo, useState } from 'react';
import { PageHeader } from '../components/PageHeader';

const shapes = ['circle', 'square', 'triangle'] as const;

export function ShapeMatchGamePage() {
  const [target, setTarget] = useState<(typeof shapes)[number]>('circle');
  const [message, setMessage] = useState('Find the matching shape.');
  const shuffled = useMemo(() => [...shapes].sort(() => Math.random() - 0.5), [target]);

  function choose(shape: (typeof shapes)[number]) {
    if (shape === target) {
      setMessage('Great match! Try the next one.');
      const next = shapes[(shapes.indexOf(target) + 1) % shapes.length];
      setTarget(next);
      return;
    }

    setMessage('Almost. Look carefully at the shape in the big box.');
  }

  return (
    <>
      <PageHeader
        eyebrow="Shape game"
        title="Shape Match"
        description="Tap the shape that matches the target."
      />
      <section className="gameSurface shapeGame">
        <div className="targetBox">
          <span className={`shape ${target}`} />
        </div>
        <div className="shapeChoices">
          {shuffled.map((shape) => (
            <button key={shape} type="button" onClick={() => choose(shape)} aria-label={`Choose ${shape}`}>
              <span className={`shape ${shape}`} />
            </button>
          ))}
        </div>
        <p className="gameMessage">{message}</p>
      </section>
    </>
  );
}
