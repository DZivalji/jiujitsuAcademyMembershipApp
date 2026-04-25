import { PlaceholderState } from "@/components/common/placeholder-state";
import { Card } from "@/components/ui/card";

export function ReportsWorkspacePreview() {
  return (
    <div className="space-y-6">
      <PlaceholderState
        eyebrow="Reports Workspace"
        title="Reporting routes are reserved for later delivery"
        description="The navigation and page shell are ready, so report tables, export actions, and filters can be layered in without changing the app structure."
      />
      <Card className="space-y-3">
        <div className="rounded-2xl border border-white/10 bg-white/4 p-4">
          <p className="text-sm font-semibold text-white">Attendance trends</p>
          <p className="mt-2 text-sm text-slate-300">Placeholder for attendance summaries and CSV exports.</p>
        </div>
        <div className="rounded-2xl border border-white/10 bg-white/4 p-4">
          <p className="text-sm font-semibold text-white">Membership expirations</p>
          <p className="mt-2 text-sm text-slate-300">Reserved for expiring membership and retention reporting.</p>
        </div>
      </Card>
    </div>
  );
}
