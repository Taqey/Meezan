import { useCallback } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { StyleProp, ViewInstance, ViewStyle } from 'react-native';
import { tourSpots } from '@/lib/tour/tourStore';
import type { TourSpotName } from './TOUR';

/** Marks a place the tour can light up. */
export function TourSpot({ name, children, style }: { name: TourSpotName; children: ReactNode; style?: StyleProp<ViewStyle> }) {
  const keep = useCallback((view: ViewInstance | null) => { if (view) tourSpots.set(name, view); else tourSpots.delete(name); }, [name]);
  return <View ref={keep} collapsable={false} style={style}>{children}</View>;
}
