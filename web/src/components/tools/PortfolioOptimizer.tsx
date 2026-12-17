'use client';

import { usePortfolioOptimizerState } from '@/hooks/tools/usePortfolioOptimizerState';
import { OptimizerControlsBar } from './OptimizerControlsBar';
import { OptimizerAssetPicker } from './OptimizerAssetPicker';
import { OptimizerResultsView } from './OptimizerResultsView';

export function PortfolioOptimizer() {
  const state = usePortfolioOptimizerState();

  return (
    <div className="flex flex-col gap-6">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <OptimizerControlsBar
          mode={state.mode}
          onChangeMode={state.setMode}
          indexSeries={state.indexSeries}
          datasetMeta={state.datasetMeta}
          rfNetPct={state.rfNetPct}
          rfGrossPct={state.rfGrossPct}
          budgetEgp={state.budgetEgp}
          onChangeBudget={state.setBudgetEgp}
        />

        <OptimizerAssetPicker
          mode={state.mode}
          catalog={state.catalog}
          filteredCatalog={state.filteredCatalog}
          selectedTickers={state.selectedTickers}
          activePoolCount={state.activePool.length}
          sectors={state.sectors}
          activeSector={state.activeSector}
          onSelectSector={state.setActiveSector}
          search={state.search}
          onSearchChange={state.setSearch}
          loadingData={state.loadingData}
          showCustomUpload={state.showCustomUpload}
          onToggleCustomUpload={() => state.setShowCustomUpload((v) => !v)}
          customStocks={state.customStocks}
          onToggleTicker={state.toggleTicker}
          onApplyQuickPreset={state.applyQuickPreset}
          onSelectAllFiltered={state.selectAllFiltered}
          onClearSelection={state.clearSelection}
          onStocksUpload={state.onStocksUpload}
          onUpdateCustomSector={state.updateCustomSector}
          onRemoveCustomStock={state.removeCustomStock}
        />

        {state.infoNote && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[13px] font-bold">
            {state.infoNote}
          </div>
        )}

        {state.error && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-bold">
            {state.error}
          </div>
        )}

        <button
          type="button"
          disabled={state.activePool.length < 2 || state.loadingData}
          onClick={() => state.computeWithModel(state.modelType)}
          className="px-6 py-3 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14.5px] disabled:opacity-45 cursor-pointer"
        >
          حساب الأوزان المثلى للمحفظة ({state.activePool.length} سهم)
        </button>
      </div>

      {state.result && (
        <OptimizerResultsView
          result={state.result}
          modelType={state.modelType}
          budgetEgp={state.budgetEgp}
          copied={state.copied}
          onSwitchModel={state.handleModelSwitch}
          onCopySummary={() => void state.copySummary()}
          onExportCsv={state.exportCsv}
        />
      )}
    </div>
  );
}
