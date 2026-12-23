/** Tiles of a map: size is market value, or the number of stocks for indices. */
export interface MapTileDto {
  key: string;
  name: string;
  size: number;
  changePct?: number;
}
