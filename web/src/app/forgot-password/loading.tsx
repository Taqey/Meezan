export default function ForgotPasswordLoading() {
  return (
    <div className="min-h-[calc(100vh-120px)] flex items-center justify-center px-4 py-10">
      <div className="w-full max-w-[440px] rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 animate-pulse space-y-4">
        <div className="h-7 w-40 rounded-lg bg-[var(--surface-subtle)]" />
        <div className="h-4 w-64 rounded-lg bg-[var(--surface-subtle)]" />
        <div className="h-11 w-full rounded-xl bg-[var(--surface-subtle)]" />
        <div className="h-11 w-full rounded-full bg-[var(--surface-subtle)]" />
      </div>
    </div>
  );
}
