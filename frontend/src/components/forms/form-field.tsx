import type { ReactNode } from "react";

type FormFieldProps = {
  label: string;
  hint?: string;
  htmlFor: string;
  children: ReactNode;
};

export function FormField({ label, hint, htmlFor, children }: FormFieldProps) {
  return (
    <label htmlFor={htmlFor} className="block space-y-2">
      <span className="text-sm font-medium text-slate-100">{label}</span>
      {children}
      {hint ? <span className="text-xs text-muted">{hint}</span> : null}
    </label>
  );
}
