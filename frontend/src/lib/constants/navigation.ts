import type { NavigationItem } from "@/types/navigation";

export const adminNavigation: NavigationItem[] = [
  {
    href: "/admin/dashboard",
    label: "Dashboard",
    description: "Overview, KPIs, and operational alerts.",
  },
  {
    href: "/admin/members",
    label: "Members",
    description: "Search, review, and manage member records.",
  },
  {
    href: "/admin/memberships",
    label: "Memberships",
    description: "Track plans, renewals, and status changes.",
  },
  {
    href: "/admin/sessions",
    label: "Sessions",
    description: "Schedule classes and monitor capacity.",
  },
  {
    href: "/admin/reports",
    label: "Reports",
    description: "Attendance and membership reporting views.",
  },
];
