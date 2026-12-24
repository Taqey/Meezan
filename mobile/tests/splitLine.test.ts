import { splitLine } from '@/components/charts/splitLine';

const up = [{ x: 0, y: 100 }, { x: 10, y: 0 }];

describe('splitLine', () => {
  it('cuts the line where it crosses the average', () => {
    const cut = splitLine(up, 50);
    expect(cut.below).toBe('M0.0 100.0L5.0 50.0');
    expect(cut.above).toBe('M5.0 50.0L10.0 0.0');
  });
  it('stays one stroke while it is on one side', () => {
    expect(splitLine([...up, { x: 20, y: 10 }], 200).above).toBe('M0.0 100.0L10.0 0.0L20.0 10.0');
  });
  it('draws only what is already revealed', () => {
    expect(splitLine(up, 200, 5).above).toBe('M0.0 100.0L5.0 50.0');
    expect(splitLine(up, 200, 0)).toEqual({ above: '', below: '', aboveArea: '', belowArea: '' });
  });
  it('has nothing to draw for one point', () => expect(splitLine([{ x: 0, y: 1 }], 5).below).toBe(''));
});
