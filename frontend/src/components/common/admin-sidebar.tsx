"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { BrandMark } from "@/components/common/brand-mark";
import { adminNavigation } from "@/lib/constants/navigation";
import { cn } from "@/lib/utils/cn";

export function AdminSidebar() {
  const pathname = usePathname();

  return (
    <aside className="panel-surface sticky top-6 flex h-fit flex-col gap-6 rounded-[32px] p-5">
      <BrandMark />
      <div className="space-y-2">
        {adminNavigation.map((item) => {
          const isActive = pathname === item.href;

          return (
            <Link
              key={item.href}
              href={item.href}
              className={cn(
                "block rounded-2xl border px-4 py-3 transition",
                isActive
                  ? "border-primary/50 bg-primary/16 text-white"
                  : "border-transparent bg-white/3 text-slate-300 hover:border-white/10 hover:bg-white/6 hover:text-white",
              )}
            >
              <p className="text-sm font-semibold">{item.label}</p>
              <p className="mt-1 text-xs leading-5 text-slate-400">
                {item.description}
              </p>
            </Link>
          );
        })}
      </div>
    </aside>
  );
}
