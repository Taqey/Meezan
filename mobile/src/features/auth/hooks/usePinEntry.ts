import { useCallback, useState } from 'react';

const LENGTH = 4;

/** Collects four digits, then asks `check`. A message means they were wrong. */
export function usePinEntry(check: (pin: string) => Promise<string | null>) {
  const [pin, setPin] = useState('');
  const [error, setError] = useState('');
  const [shakes, setShakes] = useState(0);
  const [good, setGood] = useState(false);
  const reset = useCallback(() => { setPin(''); setGood(false); setError(''); }, []);
  const press = (key: string) => {
    if (good || (pin.length === LENGTH && key !== 'del')) return;
    const next = key === 'del' ? pin.slice(0, -1) : pin + key;
    setPin(next);
    setError('');
    if (next.length < LENGTH) return;
    setTimeout(() => void check(next).then((message) => {
      if (message === null) { setGood(true); return; }
      setError(message);
      setShakes((n) => n + 1);
      setTimeout(() => setPin(''), 260);
    }), 220);
  };
  return { count: pin.length, error, shakes, good, press, reset };
}
