import { cn } from "@/lib/utils/cn";

export function MemberStatusChip({
  status,
}: {
  status: "Active" | "ExpiringSoon" | "Paused";
}) {
  return (
    <span
      className={cn(
        "inline-flex rounded-full px-3 py-1 text-xs font-semibold",
        status === "Active" && "bg-success/16 text-green-200",
        status === "ExpiringSoon" && "bg-warning/16 text-amber-200",
        status === "Paused" && "bg-white/10 text-slate-200",
      )}
    >
      {status}
    </span>
  );
}
