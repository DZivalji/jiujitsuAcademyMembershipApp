export function LoadingScreen({ label }: { label: string }) {
  return (
    <div className="page-shell flex min-h-screen items-center justify-center py-8">
      <div className="panel-surface flex w-full max-w-2xl flex-col items-center gap-4 rounded-[32px] p-10 text-center">
        <div className="h-12 w-12 animate-spin rounded-full border-4 border-white/12 border-t-primary" />
        <div className="space-y-2">
          <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
            Loading
          </p>
          <h1 className="text-2xl font-semibold text-white">{label}</h1>
          <p className="max-w-lg text-sm leading-7 text-slate-300">
            Shared loading state pattern for admin workflows and public check-in pages.
          </p>
        </div>
      </div>
    </div>
  );
}
