import { useMemo, useState } from 'react';
import { PageHeader } from '../components/PageHeader';

function makeQuestion() {
  const operation = Math.random() > 0.5 ? 'plus' : 'minus';
  const left = Math.floor(Math.random() * 10) + 1;
  const right = operation === 'plus'
    ? Math.floor(Math.random() * 10) + 1
    : Math.floor(Math.random() * left) + 1;
  const answer = operation === 'plus' ? left + right : left - right;
  const symbol = operation === 'plus' ? '+' : '-';
  const options = Array.from(new Set([answer, answer + 1, Math.max(0, answer - 1), answer + 2]))
    .slice(0, 4)
    .sort(() => Math.random() - 0.5);

  return { left, right, answer, symbol, options };
}

export function MathGamePage() {
  const [round, setRound] = useState(1);
  const [stars, setStars] = useState(0);
  const question = useMemo(makeQuestion, [round]);
  const [message, setMessage] = useState('Choose the answer.');

  function answer(value: number) {
    if (value === question.answer) {
      setStars((current) => current + 3);
      setMessage('Correct! Three stars for you.');
      setRound((current) => current + 1);
      return;
    }

    setMessage(`Good try. The answer is ${question.answer}.`);
    setRound((current) => current + 1);
  }

  return (
    <>
      <PageHeader
        eyebrow="Math game"
        title="Math Pop"
        description="Practice tiny addition and subtraction questions."
      />
      <section className="gameSurface mathGame">
        <div className="scorePill">Stars: {stars}</div>
        <p className="mathQuestion">{question.left} {question.symbol} {question.right} = ?</p>
        <div className="answerGrid">
          {question.options.map((option) => (
            <button type="button" key={option} onClick={() => answer(option)}>
              {option}
            </button>
          ))}
        </div>
        <p className="gameMessage">{message}</p>
      </section>
    </>
  );
}
