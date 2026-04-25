export function CheckInStatusBadge({
  label,
  tone,
}: {
  label: string;
  tone: "ready" | "caution";
}) {
  return (
    <span
      className={
        tone === "ready"
          ? "inline-flex rounded-full bg-secondary/16 px-3 py-1 text-xs font-semibold text-teal-100"
          : "inline-flex rounded-full bg-warning/16 px-3 py-1 text-xs font-semibold text-amber-100"
      }
    >
      {label}
    </span>
  );
}
