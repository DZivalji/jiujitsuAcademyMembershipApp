import { Card } from "@/components/ui/card";
import { siteConfig } from "@/lib/constants/site";

export function PublicHero() {
  return (
    <div className="space-y-6">
      <div className="space-y-4">
        <p className="text-xs font-semibold uppercase tracking-[0.32em] text-secondary">
          Phase 2 Frontend Foundation
        </p>
        <h1 className="max-w-2xl text-balance text-4xl font-semibold tracking-tight text-white sm:text-5xl">
          Real-world academy workflows, ready for admin and fast front-desk check-in.
        </h1>
        <p className="max-w-2xl text-base leading-7 text-slate-300">
          {siteConfig.description} This setup keeps admin work structured and
          prepares the public check-in experience for phones and tablets.
        </p>
      </div>

      <Card className="grid gap-4 sm:grid-cols-3">
        <div>
          <p className="text-xs uppercase tracking-[0.28em] text-muted">Admin</p>
          <p className="mt-2 text-sm text-slate-200">
            Member management, memberships, sessions, and reports.
          </p>
        </div>
        <div>
          <p className="text-xs uppercase tracking-[0.28em] text-muted">Check-In</p>
          <p className="mt-2 text-sm text-slate-200">
            Fast PIN-first member flow with larger touch targets in mind.
          </p>
        </div>
        <div>
          <p className="text-xs uppercase tracking-[0.28em] text-muted">Contract</p>
          <p className="mt-2 text-sm text-slate-200">
            Shared route, folder, and API-ready structure for later phases.
          </p>
        </div>
      </Card>
    </div>
  );
}
