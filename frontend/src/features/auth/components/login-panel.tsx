"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { applyApiValidationErrors } from "@/lib/api/validation";
import { ApiClientError } from "@/lib/api/client";
import { mapApiErrorCodeToMessage } from "@/lib/api/error-messages";
import { bootstrapSession, loginWithPassword } from "@/lib/auth/auth-api";
import { getStoredSession, setStoredSession } from "@/lib/auth/session";
import {
  loginFormSchema,
  type LoginFormValues,
} from "@/lib/validations/login-form-schema";
import { FormField } from "@/components/forms/form-field";
import { Alert } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";

export function LoginPanel() {
  const [notice, setNotice] = useState<string | null>(null);
  const router = useRouter();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginFormSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  });

  useEffect(() => {
    let isMounted = true;

    const existingSession = getStoredSession();
    if (existingSession) {
      router.replace("/admin/dashboard");
      router.refresh();
      return;
    }

    void bootstrapSession()
      .then(() => {
        if (!isMounted) {
          return;
        }

        router.replace("/admin/dashboard");
        router.refresh();
      })
      .catch(() => {
        // A missing or expired refresh cookie is expected on public login loads.
      });

    return () => {
      isMounted = false;
    };
  }, [router]);

  const onSubmit = handleSubmit(async (values) => {
    setNotice(null);

    try {
      const loginResponse = await loginWithPassword(values);

      setStoredSession({
        accessToken: loginResponse.accessToken,
        tokenType: loginResponse.tokenType,
        expiresAtUtc: loginResponse.expiresAtUtc,
        user: loginResponse.user,
      });

      router.push("/admin/dashboard");
      router.refresh();
    } catch (error) {
      const mappedValidationErrors = applyApiValidationErrors(error, setError);

      if (mappedValidationErrors) {
        return;
      }

      const message =
        error instanceof ApiClientError
          ? error.message
          : mapApiErrorCodeToMessage(null);

      setNotice(message);
    }
  });

  return (
    <Card className="w-full max-w-xl space-y-6">
      <div className="space-y-2">
        <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
          Admin Access
        </p>
        <h2 className="text-2xl font-semibold text-white">Sign in to the academy workspace</h2>
        <p className="text-sm leading-7 text-slate-300">
          Use your admin email and password to enter the academy workspace.
        </p>
      </div>

      {notice ? (
        <Alert title="Sign-In Status" tone="info">
          {notice}
        </Alert>
      ) : null}

      <form className="space-y-4" onSubmit={onSubmit}>
        <FormField
          htmlFor="email"
          label="Email"
          error={errors.email?.message}
          hint="Use the academy admin account configured in the backend."
        >
          <Input
            id="email"
            type="email"
            placeholder="admin@academy.local"
            {...register("email")}
          />
        </FormField>
        <FormField
          htmlFor="password"
          label="Password"
          error={errors.password?.message}
        >
          <Input
            id="password"
            type="password"
            placeholder="Enter your password"
            {...register("password")}
          />
        </FormField>
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <Button className="sm:min-w-40" type="submit" disabled={isSubmitting}>
            {isSubmitting ? "Checking..." : "Sign In"}
          </Button>
          <Link href="/check-in" className="text-sm font-medium text-secondary hover:text-white">
            Open public check-in screen
          </Link>
        </div>
      </form>
    </Card>
  );
}
