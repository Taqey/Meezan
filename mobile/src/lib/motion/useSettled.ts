import { useEffect, useState } from 'react';

/** The value once it has stopped changing, so typing does not send a request per letter. */
export function useSettled<T>(value: T, wait = 280): T {
  const [settled, setSettled] = useState(value);
  useEffect(() => {
    const timer = setTimeout(() => setSettled(value), wait);
    return () => clearTimeout(timer);
  }, [value, wait]);
  return settled;
}
