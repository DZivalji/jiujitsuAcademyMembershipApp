"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { BrandMark } from "@/components/common/brand-mark";
import { Button } from "@/components/ui/button";
import { logoutAndClearSession } from "@/lib/auth/auth-api";
import { getStoredSession, subscribeToSessionChanges } from "@/lib/auth/session";
import { adminNavigation } from "@/lib/constants/navigation";
import { cn } from "@/lib/utils/cn";

export function AdminSidebar() {
  const pathname = usePathname();
  const router = useRouter();
  const [currentSession, setCurrentSession] = useState(() => getStoredSession());
  const [isSigningOut, setIsSigningOut] = useState(false);

  useEffect(() => {
    return subscribeToSessionChanges((session) => {
      setCurrentSession(session);
    });
  }, []);

  async function handleLogout() {
    setIsSigningOut(true);

    try {
      await logoutAndClearSession();
    } finally {
      setIsSigningOut(false);
      router.push("/login");
      router.refresh();
    }
  }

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
      <div className="mt-auto space-y-4 rounded-[24px] border border-white/10 bg-white/4 p-4">
        {currentSession ? (
          <div className="space-y-1">
            <p className="text-xs font-semibold uppercase tracking-[0.24em] text-secondary">
              Signed In
            </p>
            <p className="text-sm font-semibold text-white">
              {currentSession.user.fullName}
            </p>
            <p className="text-xs text-slate-400">{currentSession.user.email}</p>
          </div>
        ) : null}
        <Button
          className="w-full"
          variant="ghost"
          onClick={handleLogout}
          disabled={isSigningOut}
        >
          {isSigningOut ? "Signing out..." : "Sign Out"}
        </Button>
      </div>
    </aside>
  );
}
