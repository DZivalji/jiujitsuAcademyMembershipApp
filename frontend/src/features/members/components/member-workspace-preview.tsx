import { PageHeader } from "@/components/layout/page-header";
import { MemberStatusChip } from "@/components/members/member-status-chip";
import { Table, TableBody, TableCell, TableHead, TableHeaderCell, TableRow } from "@/components/ui/table";

export function MemberWorkspacePreview() {
  return (
    <div className="space-y-6">
      <PageHeader
        eyebrow="Members Workspace"
        title="Prepared for search, filtering, and profile management"
        description="This route gives us the screen shell, route placement, and reusable member-facing visual language before CRUD and API integration begin."
      />
      <Table>
        <TableHead>
          <tr>
            <TableHeaderCell>Member</TableHeaderCell>
            <TableHeaderCell>Status</TableHeaderCell>
            <TableHeaderCell>Notes</TableHeaderCell>
          </tr>
        </TableHead>
        <TableBody>
          <TableRow>
            <TableCell className="font-semibold text-white">Ivan Horvat</TableCell>
            <TableCell>
              <MemberStatusChip status="Active" />
            </TableCell>
            <TableCell>Evening class preference · last check-in yesterday</TableCell>
          </TableRow>
          <TableRow>
            <TableCell className="font-semibold text-white">Mia Carter</TableCell>
            <TableCell>
              <MemberStatusChip status="ExpiringSoon" />
            </TableCell>
            <TableCell>Renewal due this week</TableCell>
          </TableRow>
        </TableBody>
      </Table>
    </div>
  );
}
