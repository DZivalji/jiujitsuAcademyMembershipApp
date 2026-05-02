import Link from "next/link";
import { EmptyState } from "@/components/ui/empty-state";
import { Button } from "@/components/ui/button";

export default function NotFound() {
  return (
    <main className="page-shell min-h-screen py-8">
      <EmptyState
        eyebrow="Not Found"
        title="That page does not exist in the current academy workspace"
        description="The shared not-found pattern is ready for future routes and protected navigation flows."
        action={
          <Link href="/login">
            <Button>Return To Login</Button>
          </Link>
        }
      />
    </main>
  );
}
