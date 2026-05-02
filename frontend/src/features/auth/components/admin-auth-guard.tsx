"use client";

import { useEffect, useState } from "react";
import type { ReactNode } from "react";
import { useRouter } from "next/navigation";
import { LoadingScreen } from "@/components/common/loading-screen";
import { bootstrapSession } from "@/lib/auth/auth-api";
import {
  clearStoredSession,
  getStoredSession,
  subscribeToSessionChanges,
} from "@/lib/auth/session";

type AdminAuthGuardProps = {
  children: ReactNode;
};

type AuthStatus = "loading" | "authenticated" | "unauthenticated";

export function AdminAuthGuard({ children }: AdminAuthGuardProps) {
  const router = useRouter();
  const [authStatus, setAuthStatus] = useState<AuthStatus>(() =>
    getStoredSession() ? "authenticated" : "loading",
  );

  useEffect(() => {
    let isMounted = true;
    const unsubscribe = subscribeToSessionChanges((session) => {
      if (!isMounted) {
        return;
      }

      setAuthStatus(session ? "authenticated" : "unauthenticated");
    });

    const existingSession = getStoredSession();
    if (!existingSession) {
      void bootstrapSession()
        .then(() => {
          if (isMounted) {
            setAuthStatus("authenticated");
          }
        })
        .catch(() => {
          clearStoredSession();
          if (isMounted) {
            setAuthStatus("unauthenticated");
          }
        });
    }

    return () => {
      isMounted = false;
      unsubscribe();
    };
  }, []);

  useEffect(() => {
    if (authStatus === "unauthenticated") {
      router.replace("/login");
      router.refresh();
    }
  }, [authStatus, router]);

  if (authStatus !== "authenticated") {
    return <LoadingScreen label="Checking your admin session..." />;
  }

  return <>{children}</>;
}
