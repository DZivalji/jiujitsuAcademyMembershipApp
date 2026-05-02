import type { ReactNode } from "react";
import { Card } from "@/components/ui/card";

type EmptyStateProps = {
  eyebrow: string;
  title: string;
  description: string;
  action?: ReactNode;
};

export function EmptyState({
  eyebrow,
  title,
  description,
  action,
}: EmptyStateProps) {
  return (
    <Card className="space-y-4 text-center">
      <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
        {eyebrow}
      </p>
      <div className="space-y-2">
        <h2 className="text-2xl font-semibold text-white">{title}</h2>
        <p className="mx-auto max-w-xl text-sm leading-7 text-slate-300">
          {description}
        </p>
      </div>
      {action ? <div className="flex justify-center">{action}</div> : null}
    </Card>
  );
}
