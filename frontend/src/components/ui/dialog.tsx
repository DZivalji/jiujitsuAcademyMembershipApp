"use client";

import type { ReactNode } from "react";
import { cn } from "@/lib/utils/cn";

type DialogProps = {
  open: boolean;
  title: string;
  description?: string;
  children?: ReactNode;
  footer?: ReactNode;
};

export function Dialog({
  open,
  title,
  description,
  children,
  footer,
}: DialogProps) {
  if (!open) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-950/72 p-4 backdrop-blur-sm">
      <div className="panel-surface w-full max-w-xl rounded-[32px] p-6">
        <div className="space-y-2">
          <h2 className="text-2xl font-semibold text-white">{title}</h2>
          {description ? (
            <p className="text-sm leading-7 text-slate-300">{description}</p>
          ) : null}
        </div>
        <div className="mt-6">{children}</div>
        {footer ? <div className={cn("mt-6 flex justify-end gap-3")}>{footer}</div> : null}
      </div>
    </div>
  );
}
