import Link from "next/link";
import { FormField } from "@/components/forms/form-field";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";

export function LoginPanel() {
  return (
    <Card className="w-full max-w-xl space-y-6">
      <div className="space-y-2">
        <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
          Admin Access
        </p>
        <h2 className="text-2xl font-semibold text-white">Sign in to the academy workspace</h2>
        <p className="text-sm leading-7 text-slate-300">
          This is the Phase 2 foundation screen. Authentication flows and session
          handling are prepared to land in the next frontend step.
        </p>
      </div>

      <form className="space-y-4">
        <FormField
          htmlFor="email"
          label="Email"
          hint="Admin credentials will be wired when auth foundation work begins."
        >
          <Input id="email" type="email" placeholder="admin@academy.local" />
        </FormField>
        <FormField htmlFor="password" label="Password">
          <Input id="password" type="password" placeholder="Enter your password" />
        </FormField>
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <Button className="sm:min-w-40">Sign In</Button>
          <Link href="/check-in" className="text-sm font-medium text-secondary hover:text-white">
            Open public check-in screen
          </Link>
        </div>
      </form>
    </Card>
  );
}
