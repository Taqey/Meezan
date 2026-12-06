## Responsive UX, Zero-Freeze & Exact-Layout Skeletons (Permanent Rule)

1. **Zero `O(N×M)` or Regex Work Inside Render / `.sort()` / `.filter()`:**
   - Precompute normalized keys, matched snapshots, returns, logos, and search haystacks ONCE in `useMemo` or a `Map` before sorting or filtering.
   - Never call multi-pass matchers or regex classifiers inside a `.sort()` comparator or JSX `.map()`.
2. **Non-Blocking Interactive Controls:**
   - Wrap filter, sort, search, and tab state updates in `React.useTransition` (or `useDeferredValue` for high-frequency inputs) so clicks and checkboxes respond immediately without freezing the main thread.
3. **Exact Layout-Matched Skeletons:**
   - Every table, card grid, and detail panel must render a skeleton matching the exact column count, responsive `hidden sm/md/lg:table-cell` breakpoints, and dimensions of the loaded content whenever `loading || isPending` is true.
4. **Route-Level `loading.tsx` Required:**
   - Every Next.js App Router page (`app/**/page.tsx`) must ship with a sibling `loading.tsx` matching that page's layout.
5. **Zero Horizontal Scroll & Zero CLS Across All Viewports (`320px` – `1440px`):**
   - Never force horizontal scrolling (`scrollWidth <= innerWidth`) on the page or inside table/card containers at `320px`, `390px`, `768px`, or `1440px`.
   - Reserve fixed vertical height for filter/chip slots so toggling filters never shifts the page up or down (`CLS = 0`).
