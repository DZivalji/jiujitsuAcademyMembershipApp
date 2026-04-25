import { PlaceholderState } from "@/components/common/placeholder-state";
import { MemberStatusChip } from "@/components/members/member-status-chip";
import { Card } from "@/components/ui/card";

export function MemberWorkspacePreview() {
  return (
    <div className="space-y-6">
      <PlaceholderState
        eyebrow="Members Workspace"
        title="Prepared for search, filtering, and profile management"
        description="This route gives us the screen shell, route placement, and reusable member-facing visual language before CRUD and API integration begin."
      />
      <Card className="space-y-4">
        <div className="flex items-center justify-between rounded-2xl border border-white/10 bg-white/4 px-4 py-3">
          <div>
            <p className="text-sm font-semibold text-white">Ivan Horvat</p>
            <p className="text-xs text-slate-400">Evening class preference · last check-in yesterday</p>
          </div>
          <MemberStatusChip status="Active" />
        </div>
        <div className="flex items-center justify-between rounded-2xl border border-white/10 bg-white/4 px-4 py-3">
          <div>
            <p className="text-sm font-semibold text-white">Mia Carter</p>
            <p className="text-xs text-slate-400">Renewal due this week</p>
          </div>
          <MemberStatusChip status="ExpiringSoon" />
        </div>
      </Card>
    </div>
  );
}
