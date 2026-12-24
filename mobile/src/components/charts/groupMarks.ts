export interface ChartMark<T> {
  /** Where the mark stands. */
  x: number;
  events: T[];
}

/** One mark for events that would touch each other. It stands on the newest of them. */
export function groupMarks<T>(events: readonly T[], at: (event: T) => number, apart: number): ChartMark<T>[] {
  const marks: ChartMark<T>[] = [];
  for (const event of events) {
    const x = at(event);
    const last = marks[marks.length - 1];
    if (last && x - last.x < apart) { last.events.push(event); last.x = x; } else marks.push({ x, events: [event] });
  }
  return marks;
}
