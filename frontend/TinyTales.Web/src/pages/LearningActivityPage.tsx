import { useMemo, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { learningActivities } from '../data/mockData';

type Exercise = {
  question: string;
  options: string[];
  answer: string;
  objects?: number;
};

function shuffle(values: string[]) {
  return [...values].sort(() => Math.random() - 0.5);
}

function numberOptions(answer: number, minimum: number, maximum: number) {
  const options = new Set<number>([answer]);

  for (const value of [answer - 1, answer + 1, answer + 2, answer - 2]) {
    if (value >= minimum && value <= maximum) {
      options.add(value);
    }
  }

  for (let value = minimum; options.size < 4 && value <= maximum; value += 1) {
    options.add(value);
  }

  return shuffle([...options].slice(0, 4).map(String));
}

function createExercise(slug: string): Exercise {
  if (slug === 'addition-1-to-10') {
    const left = Math.floor(Math.random() * 10) + 1;
    const right = Math.floor(Math.random() * 10) + 1;
    const answer = left + right;

    return {
      question: `${left} + ${right} = ?`,
      answer: String(answer),
      options: numberOptions(answer, 1, 20),
    };
  }

  if (slug === 'subtraction-1-to-10') {
    const left = Math.floor(Math.random() * 10) + 1;
    const right = Math.floor(Math.random() * left) + 1;
    const answer = left - right;

    return {
      question: `${left} - ${right} = ?`,
      answer: String(answer),
      options: numberOptions(answer, 0, 10),
    };
  }

  if (slug === 'count-objects') {
    const answer = Math.floor(Math.random() * 10) + 1;

    return {
      question: 'How many stars do you see?',
      answer: String(answer),
      options: numberOptions(answer, 1, 10),
      objects: answer,
    };
  }

  if (slug === 'match-number-to-quantity') {
    const answer = Math.floor(Math.random() * 6) + 1;

    return {
      question: `Which group shows ${answer}?`,
      answer: String(answer),
      options: numberOptions(answer, 1, 6),
    };
  }

  const left = Math.floor(Math.random() * 10) + 1;
  const right = Math.floor(Math.random() * 10) + 1;
  const answer = left > right ? '>' : left < right ? '<' : '=';

  return {
    question: `${left} ? ${right}`,
    answer,
    options: ['>', '<', '='],
  };
}

export function LearningActivityPage() {
  const { slug } = useParams();
  const activity = learningActivities.find((item) => item.slug === slug);
  const [round, setRound] = useState(1);
  const [stars, setStars] = useState(0);
  const [message, setMessage] = useState('Choose an answer.');
  const exercise = useMemo(() => createExercise(slug ?? ''), [slug, round]);

  if (!activity) {
    return (
      <section className="pageHeader">
        <p className="eyebrow">Activity missing</p>
        <h1>We could not find that activity.</h1>
        <Link className="primaryButton" to="/learning">Back to learning</Link>
      </section>
    );
  }

  function submitAnswer(value: string) {
    if (value === exercise.answer) {
      setStars((current) => current + 3);
      setMessage('Correct! You earned 3 stars.');
    } else {
      setMessage(`Good try. The answer is ${exercise.answer}.`);
    }

    setRound((current) => current + 1);
  }

  return (
    <>
      <section className="pageHeader learningHeader">
        <Link className="backLink" to="/learning">Learning</Link>
        <p className="eyebrow">{activity.activityType}</p>
        <h1>{activity.title}</h1>
        <p>{activity.prompt}</p>
      </section>

      <section className="learningExercise">
        <div className="scorePill">Stars: {stars}</div>
        <p className="learningQuestion">{exercise.question}</p>

        {exercise.objects ? (
          <div className="objectCounter" aria-label={`${exercise.objects} stars`}>
            {Array.from({ length: exercise.objects }).map((_, index) => (
              <span key={index}>*</span>
            ))}
          </div>
        ) : null}

        {slug === 'match-number-to-quantity' ? (
          <div className="quantityGrid">
            {exercise.options.map((option) => (
              <button type="button" key={option} onClick={() => submitAnswer(option)}>
                {Array.from({ length: Number(option) }).map((_, index) => (
                  <span key={index}>*</span>
                ))}
              </button>
            ))}
          </div>
        ) : (
          <div className="answerGrid">
            {exercise.options.map((option) => (
              <button type="button" key={option} onClick={() => submitAnswer(option)}>
                {option}
              </button>
            ))}
          </div>
        )}

        <p className="gameMessage">{message}</p>
      </section>
    </>
  );
}
