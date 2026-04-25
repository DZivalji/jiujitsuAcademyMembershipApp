import { PlaceholderState } from "@/components/common/placeholder-state";
import { Card } from "@/components/ui/card";

export function MembershipWorkspacePreview() {
  return (
    <div className="space-y-6">
      <PlaceholderState
        eyebrow="Memberships Workspace"
        title="Ready for plan assignment, renewal, and status flows"
        description="The screen structure is in place so membership forms and tables can be added in later phases without revisiting navigation or page composition."
      />
      <Card className="grid gap-4 md:grid-cols-2">
        <div className="rounded-2xl border border-white/10 bg-white/4 p-4">
          <p className="text-sm font-semibold text-white">Monthly Unlimited</p>
          <p className="mt-2 text-sm text-slate-300">Plan cards and lifecycle actions will slot into this area.</p>
        </div>
        <div className="rounded-2xl border border-white/10 bg-white/4 p-4">
          <p className="text-sm font-semibold text-white">Kids Program</p>
          <p className="mt-2 text-sm text-slate-300">Future pricing, status, and pause controls belong here.</p>
        </div>
      </Card>
    </div>
  );
}
