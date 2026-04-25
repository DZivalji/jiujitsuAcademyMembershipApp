import { BrandMark } from "@/components/common/brand-mark";
import { CheckInPanel } from "@/features/check-in/components/check-in-panel";

export default function CheckInPage() {
  return (
    <main className="page-shell min-h-screen py-8 lg:py-10">
      <div className="mb-8 flex items-center justify-between gap-4">
        <BrandMark />
        <p className="rounded-full border border-white/10 bg-white/4 px-4 py-2 text-xs uppercase tracking-[0.28em] text-muted">
          Public Route
        </p>
      </div>
      <CheckInPanel />
    </main>
  );
}
