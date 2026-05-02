import type { ReactNode } from "react";

type FormFieldProps = {
  label: string;
  hint?: string;
  error?: string;
  htmlFor: string;
  children: ReactNode;
};

export function FormField({
  label,
  hint,
  error,
  htmlFor,
  children,
}: FormFieldProps) {
  return (
    <label htmlFor={htmlFor} className="block space-y-2">
      <span className="text-sm font-medium text-slate-100">{label}</span>
      {children}
      {error ? (
        <span className="text-xs font-medium text-red-200">{error}</span>
      ) : hint ? (
        <span className="text-xs text-muted">{hint}</span>
      ) : null}
    </label>
  );
}
