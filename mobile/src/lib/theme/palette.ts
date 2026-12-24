/** Colour tokens taken from the approved prototype. Every screen reads colours from here only. */
const light = {
  accent: '#10B981', onAccent: '#06150F', accentSoft: '#DDF5EB', onAccentSoft: '#0A6B4C', second: '#E3EAF4', onSecond: '#1B3556', panelSecond: '#2C3D57', onPanelSecond: '#E3EDFA', skin: '#E9B48C', skinShade: '#D79C72', hair: '#14171C', text: '#14171C', bg: '#FFFFFF', surface: '#F4F5F7', primary: '#14171C', onPrimary: '#FFFFFF',
  muted: '#4A5058', placeholder: '#575E67', line: '#858B94', separator: '#E3E6EA', segment: '#ECEEF1', cardSegment: '#DDE0E5', thumb: '#FFFFFF',
  dock: '#FFFFFF', dockText: '#575E67', positive: '#0A6B4C', negative: '#A82212', error: '#C42A17', red: '#D6402B', green: '#0B8F63',
  pie1: '#2B6CD9', pie2: '#D97A12', pie3: '#8E44C9', pie4: '#0B8FA0', pie5: '#7E8C85', pie6: '#55635C',
  flash: '#A7F3D0', panel: '#16191F', onPanel: '#FFFFFF', panelMuted: '#C6CBD3', panelLine: '#FFFFFF2E', panelButton: '#FFFFFF1F', panelOutline: '#FFFFFF8C',
  field: '#F1F2F5', fieldFocus: '#E4E7EB', raised: '#FFFFFF', sheet: '#FFFFFF', sheetField: '#F1F2F5', sheetSurface: '#F4F5F7', sheetThumb: '#FFFFFF',
  shadow: '#14171C59', disabled: '#DFE2E6', onDisabled: '#4A5058', scrim: '#06150F8C', tourShade: '#0A0D12C7', grab: '#8FA79B', dot: '#DDE0E5', track: '#ECEEF1',
  figureUp: '#34D399', figureDown: '#FF8A7A', toggleOff: '#858B94', toggleOn: '#0B8F63', knob: '#FFFFFF', warnSurface: '#F0DFDF', errorField: '#F9E4E2',
  hue0: '#0B7A53', hue1: '#2563C9', hue2: '#A85A08', hue3: '#7E3DB8', hue4: '#B52E74', hue5: '#0A7C8C', hue6: '#525B68',
  phone: '#0E1116', phoneEdge: '#3A404A', logoBack: '#FFFFFF', logoText: '#14171C', onDanger: '#FFFFFF', tileText: '#FFFFFF',
  heatUp3: '#04633F', heatUp2: '#047857', heatUp1: '#2C7763', heatFlat: '#4A5361', heatDown1: '#A04A3E', heatDown2: '#BC301C', heatDown3: '#8F1D12', scaleMid: '#C9A23A',
  bandWeak: '#C42A17', bandWork: '#8F5500', bandGood: '#55730B', bandExcellent: '#0A6B4C',
};

export type Palette = Record<keyof typeof light, string>;

const dark: Palette = {
  accent: '#10B981', onAccent: '#06150F', accentSoft: '#17392F', onAccentSoft: '#6EE7B7', second: '#26354C', onSecond: '#D6E3F5', panelSecond: '#2C3D57', onPanelSecond: '#E3EDFA', skin: '#D9A077', skinShade: '#C08960', hair: '#07090C', text: '#F4F6F8', bg: '#0D1015', surface: '#181C23', primary: '#F4F6F8', onPrimary: '#0D1015',
  muted: '#AAB2BE', placeholder: '#A2ABB7', line: '#6A7482', separator: '#272D37', segment: '#181C23', cardSegment: '#2B323D', thumb: '#343C49',
  dock: '#1C2129', dockText: '#AAB2BE', positive: '#3DD598', negative: '#FF8F82', error: '#FF7A69', red: '#FF6B57', green: '#2ECC8F',
  pie1: '#5B93F5', pie2: '#D9842A', pie3: '#A264DD', pie4: '#17A0A8', pie5: '#7C8594', pie6: '#9AA3B1',
  flash: '#1F5B45', panel: '#171C24', onPanel: '#F4F6F8', panelMuted: '#AAB2BE', panelLine: '#FFFFFF2E', panelButton: '#FFFFFF1F', panelOutline: '#FFFFFF8C',
  field: '#1F252E', fieldFocus: '#2B323D', raised: '#2A313C', sheet: '#1B2028', sheetField: '#2A313C', sheetSurface: '#28303B', sheetThumb: '#465163',
  shadow: '#000000A6', disabled: '#2A313B', onDisabled: '#AAB2BE', scrim: '#06150F8C', tourShade: '#0A0D12C7', grab: '#8FA79B', dot: '#3A434F', track: '#2B323D',
  figureUp: '#34D399', figureDown: '#FF8A7A', toggleOff: '#6A7482', toggleOn: '#10B981', knob: '#FFFFFF', warnSurface: '#33252A', errorField: '#2F1D1E',
  hue0: '#3DD598', hue1: '#7FAEFF', hue2: '#F0A755', hue3: '#D9B8FA', hue4: '#F58BBB', hue5: '#4FCBDA', hue6: '#B4BCC8',
  phone: '#0E1116', phoneEdge: '#59616D', logoBack: '#FFFFFF', logoText: '#14171C', onDanger: '#240805', tileText: '#FFFFFF',
  heatUp3: '#04633F', heatUp2: '#047857', heatUp1: '#2C7763', heatFlat: '#4A5361', heatDown1: '#A04A3E', heatDown2: '#BC301C', heatDown3: '#8F1D12', scaleMid: '#C9A23A',
  bandWeak: '#FF7A69', bandWork: '#F0B455', bandGood: '#B9D65C', bandExcellent: '#3DD598',
};

export const palette = { light, dark } satisfies Record<'light' | 'dark', Palette>;
