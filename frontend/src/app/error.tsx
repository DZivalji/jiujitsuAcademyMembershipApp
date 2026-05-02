"use client";

import { useEffect } from "react";
import { Alert } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";

type ErrorPageProps = {
  error: Error & { digest?: string };
  reset: () => void;
};

export default function GlobalError({ error, reset }: ErrorPageProps) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <main className="page-shell min-h-screen py-8">
      <div className="space-y-6">
        <Alert title="Unexpected UI Error" tone="error">
          A shared error boundary is now in place for route failures.
        </Alert>
        <EmptyState
          eyebrow="Something Went Wrong"
          title="The page hit an unexpected error"
          description="Please retry the route. If the problem continues, this shared error pattern is where later logging and recovery guidance can be extended."
          action={<Button onClick={reset}>Try Again</Button>}
        />
      </div>
    </main>
  );
}
