import type { HTMLAttributes, ReactNode } from "react";
import { cn } from "@/lib/utils/cn";

type AlertProps = HTMLAttributes<HTMLDivElement> & {
  title: string;
  tone?: "info" | "success" | "warning" | "error";
  children?: ReactNode;
};

export function Alert({
  title,
  tone = "info",
  children,
  className,
  ...props
}: AlertProps) {
  return (
    <div
      className={cn(
        "rounded-2xl border px-4 py-3",
        tone === "info" && "border-primary/30 bg-primary/10 text-slate-100",
        tone === "success" && "border-success/30 bg-success/12 text-green-100",
        tone === "warning" && "border-warning/30 bg-warning/12 text-amber-100",
        tone === "error" && "border-danger/30 bg-danger/12 text-red-100",
        className,
      )}
      {...props}
    >
      <p className="text-sm font-semibold">{title}</p>
      {children ? <div className="mt-1 text-sm leading-6">{children}</div> : null}
    </div>
  );
}
