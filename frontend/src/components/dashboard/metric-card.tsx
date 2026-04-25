import { Card } from "@/components/ui/card";

type MetricCardProps = {
  label: string;
  value: string;
  hint: string;
};

export function MetricCard({ label, value, hint }: MetricCardProps) {
  return (
    <Card className="space-y-3">
      <p className="text-xs uppercase tracking-[0.28em] text-muted">{label}</p>
      <p className="text-3xl font-semibold text-white">{value}</p>
      <p className="text-sm text-slate-300">{hint}</p>
    </Card>
  );
}
