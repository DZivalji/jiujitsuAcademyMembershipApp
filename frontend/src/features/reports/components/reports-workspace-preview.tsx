import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";

export function ReportsWorkspacePreview() {
  return (
    <div className="space-y-6">
      <EmptyState
        eyebrow="Reports Workspace"
        title="Reporting routes are reserved for later delivery"
        description="The navigation and page shell are ready, so report tables, export actions, and filters can be layered in without changing the app structure."
        action={<Button variant="ghost">Report Filters Coming In Later Phases</Button>}
      />
    </div>
  );
}
