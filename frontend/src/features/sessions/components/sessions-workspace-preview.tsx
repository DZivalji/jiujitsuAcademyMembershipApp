import { PlaceholderState } from "@/components/common/placeholder-state";
import { SessionListItem } from "@/components/trainings/session-list-item";
import { Card } from "@/components/ui/card";

export function SessionsWorkspacePreview() {
  return (
    <div className="space-y-6">
      <PlaceholderState
        eyebrow="Sessions Workspace"
        title="Structured for scheduling, editing, and capacity tracking"
        description="This gives the team a clean route and presentation layer for training session workflows before API calls and state management are introduced."
      />
      <Card className="space-y-3">
        <SessionListItem title="Gi Fundamentals" time="Tuesday · 18:00" capacity="18 / 26" />
        <SessionListItem title="Kids Program" time="Wednesday · 17:00" capacity="8 / 20" />
        <SessionListItem title="Competition Team" time="Friday · 19:15" capacity="14 / 18" />
      </Card>
    </div>
  );
}
