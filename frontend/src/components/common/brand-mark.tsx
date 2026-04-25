import Link from "next/link";
import { cn } from "@/lib/utils/cn";

export function BrandMark({ className }: { className?: string }) {
  return (
    <Link href="/login" className={cn("inline-flex items-center gap-3", className)}>
      <span className="flex h-11 w-11 items-center justify-center rounded-2xl bg-gradient-to-br from-primary via-[#1d4ed8] to-secondary text-sm font-black text-white shadow-[0_16px_28px_rgba(37,99,235,0.28)]">
        JJ
      </span>
      <span className="flex flex-col">
        <span className="text-[0.7rem] uppercase tracking-[0.32em] text-secondary">
          Academy Ops
        </span>
        <span className="text-sm font-semibold text-foreground">
          Membership App
        </span>
      </span>
    </Link>
  );
}
