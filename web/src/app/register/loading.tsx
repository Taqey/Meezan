export default function RegisterLoading() {
  return (
    <div className="max-w-[460px] mx-auto px-4 py-14">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-7 sm:p-8 shadow-sm">
        <div className="h-7 w-44 rounded-lg bg-[var(--surface-subtle)] animate-pulse mb-2" />
        <div className="h-4 w-64 rounded bg-[var(--surface-subtle)] animate-pulse mb-6" />
        <div className="flex flex-col gap-4">
          <div className="h-11 w-full rounded-xl bg-[var(--surface-subtle)] animate-pulse" />
          <div className="h-11 w-full rounded-xl bg-[var(--surface-subtle)] animate-pulse" />
          <div className="h-11 w-full rounded-xl bg-[var(--surface-subtle)] animate-pulse" />
          <div className="h-11 w-full rounded-full bg-[var(--surface-subtle)] animate-pulse mt-2" />
        </div>
      </div>
    </div>
  );
}
