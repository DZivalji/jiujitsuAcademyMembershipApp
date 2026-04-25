import type { ButtonHTMLAttributes } from "react";
import { cn } from "@/lib/utils/cn";

type ButtonProps = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: "primary" | "secondary" | "ghost";
};

export function Button({
  className,
  variant = "primary",
  type = "button",
  ...props
}: ButtonProps) {
  return (
    <button
      type={type}
      className={cn(
        "inline-flex items-center justify-center rounded-full px-4 py-2.5 text-sm font-semibold transition duration-200",
        "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[var(--ring)] focus-visible:ring-offset-2 focus-visible:ring-offset-background",
        variant === "primary" &&
          "bg-primary text-white shadow-[0_14px_30px_rgba(37,99,235,0.28)] hover:bg-[#1d4ed8]",
        variant === "secondary" &&
          "bg-secondary/14 text-white hover:bg-secondary/22 border border-secondary/35",
        variant === "ghost" &&
          "bg-white/4 text-foreground hover:bg-white/8 border border-white/10",
        className,
      )}
      {...props}
    />
  );
}
