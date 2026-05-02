import type { ReactNode } from "react";
import { AdminSidebar } from "@/components/common/admin-sidebar";
import { AdminAuthGuard } from "@/features/auth/components/admin-auth-guard";

export default function AdminLayout({ children }: { children: ReactNode }) {
  return (
    <AdminAuthGuard>
      <div className="page-shell min-h-screen py-6 lg:py-8">
        <div className="grid gap-6 lg:grid-cols-[280px_1fr]">
          <AdminSidebar />
          <main className="space-y-6">{children}</main>
        </div>
      </div>
    </AdminAuthGuard>
  );
}
