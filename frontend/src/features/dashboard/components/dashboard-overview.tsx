import { MetricCard } from "@/components/dashboard/metric-card";
import { PlaceholderState } from "@/components/common/placeholder-state";
import { SessionListItem } from "@/components/trainings/session-list-item";

export function DashboardOverview() {
  return (
    <div className="space-y-6">
      <PlaceholderState
        eyebrow="Dashboard Foundation"
        title="A clear starting point for operational visibility"
        description="The dashboard route, layout shell, and reusable cards are ready. Later phases can plug real KPI and alert data into this structure without reshaping the page."
      />

      <div className="grid gap-4 md:grid-cols-3">
        <MetricCard label="Active Members" value="128" hint="Example metric card for future API data." />
        <MetricCard label="Expiring Soon" value="9" hint="Reserved for renewal and retention prompts." />
        <MetricCard label="Today Attendance" value="34" hint="Prepared for check-in and session stats." />
      </div>

      <div className="panel-surface rounded-[28px] p-6">
        <div className="mb-4">
          <p className="text-sm font-semibold text-white">Upcoming sessions snapshot</p>
          <p className="text-xs text-muted">Starter table alternative for fast-read operational context.</p>
        </div>
        <div className="space-y-3">
          <SessionListItem title="Morning Gi" time="07:00 to 08:00" capacity="14 / 24" />
          <SessionListItem title="No-Gi Fundamentals" time="18:00 to 19:00" capacity="12 / 30" />
        </div>
      </div>
    </div>
  );
}
