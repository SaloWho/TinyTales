import { useRef, useState } from 'react';
import { PageHeader } from '../components/PageHeader';

const colors = ['#ef476f', '#118ab2', '#06d6a0', '#ffd166', '#7c5cff', '#2d3748'];

export function PaintGamePage() {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const [color, setColor] = useState(colors[0]);
  const [isDrawing, setIsDrawing] = useState(false);

  function getPoint(event: React.PointerEvent<HTMLCanvasElement>) {
    const canvas = canvasRef.current!;
    const rect = canvas.getBoundingClientRect();
    return {
      x: (event.clientX - rect.left) * (canvas.width / rect.width),
      y: (event.clientY - rect.top) * (canvas.height / rect.height),
    };
  }

  function startDrawing(event: React.PointerEvent<HTMLCanvasElement>) {
    const canvas = canvasRef.current!;
    const context = canvas.getContext('2d')!;
    const point = getPoint(event);
    context.strokeStyle = color;
    context.lineWidth = 12;
    context.lineCap = 'round';
    context.beginPath();
    context.moveTo(point.x, point.y);
    setIsDrawing(true);
  }

  function draw(event: React.PointerEvent<HTMLCanvasElement>) {
    if (!isDrawing) {
      return;
    }

    const context = canvasRef.current!.getContext('2d')!;
    const point = getPoint(event);
    context.lineTo(point.x, point.y);
    context.stroke();
  }

  function clearCanvas() {
    const canvas = canvasRef.current!;
    canvas.getContext('2d')!.clearRect(0, 0, canvas.width, canvas.height);
  }

  return (
    <>
      <PageHeader
        eyebrow="Paint game"
        title="Paint Studio"
        description="Pick a color and draw on the canvas."
      />
      <section className="gameSurface">
        <div className="toolbar" aria-label="Paint colors">
          {colors.map((item) => (
            <button
              aria-label={`Use color ${item}`}
              className={item === color ? 'swatch selected' : 'swatch'}
              key={item}
              onClick={() => setColor(item)}
              style={{ backgroundColor: item }}
              type="button"
            />
          ))}
          <button className="smallButton" type="button" onClick={clearCanvas}>Clear</button>
        </div>
        <canvas
          ref={canvasRef}
          className="paintCanvas"
          width={900}
          height={520}
          onPointerDown={startDrawing}
          onPointerMove={draw}
          onPointerUp={() => setIsDrawing(false)}
          onPointerLeave={() => setIsDrawing(false)}
        />
      </section>
    </>
  );
}
