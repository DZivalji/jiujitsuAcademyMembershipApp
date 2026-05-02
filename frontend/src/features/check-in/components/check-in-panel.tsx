"use client";

import { useState } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { CheckInStatusBadge } from "@/components/attendance/check-in-status-badge";
import { FormField } from "@/components/forms/form-field";
import { Alert } from "@/components/ui/alert";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { SessionListItem } from "@/components/trainings/session-list-item";
import {
  checkInFormSchema,
  type CheckInFormValues,
} from "@/lib/validations/check-in-form-schema";

export function CheckInPanel() {
  const [submittedPin, setSubmittedPin] = useState<string | null>(null);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<CheckInFormValues>({
    resolver: zodResolver(checkInFormSchema),
    defaultValues: {
      sessionId: "nogi-fundamentals",
      pin: "",
    },
  });

  const onSubmit = handleSubmit(async (values) => {
    await Promise.resolve(values);
    setSubmittedPin(values.pin);
  });

  return (
    <div className="grid gap-6 lg:grid-cols-[1.1fr_0.9fr]">
      <Card className="space-y-6">
        <div className="flex items-center justify-between gap-4">
          <div className="space-y-2">
            <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
              Public Check-In
            </p>
            <h1 className="text-3xl font-semibold text-white">Fast member entry for busy class changes</h1>
          </div>
          <CheckInStatusBadge label="Tablet Ready" tone="ready" />
        </div>

        {submittedPin ? (
          <Alert title="Check-In Form Ready" tone="success">
            Validation passed for PIN ending in {submittedPin.slice(-2)}. The
            attendance API hook-up is planned for the later session/check-in phase.
          </Alert>
        ) : null}

        <form className="space-y-4" onSubmit={onSubmit}>
          <FormField
            htmlFor="sessionId"
            label="Session"
            error={errors.sessionId?.message}
            hint="Session selection and API-backed lookup will arrive in later frontend steps."
          >
            <Input
              id="sessionId"
              placeholder="Select or scan a session"
              {...register("sessionId")}
            />
          </FormField>
          <FormField htmlFor="pin" label="Member PIN" error={errors.pin?.message}>
            <Input
              id="pin"
              inputMode="numeric"
              pattern="[0-9]*"
              placeholder="Enter 4-digit PIN"
              {...register("pin")}
            />
          </FormField>
          <Button className="w-full sm:w-auto" type="submit" disabled={isSubmitting}>
            {isSubmitting ? "Checking..." : "Check In Member"}
          </Button>
        </form>
      </Card>

      <Card className="space-y-4">
        <div className="flex items-center justify-between">
          <div>
            <p className="text-sm font-semibold text-white">Today&apos;s Sessions</p>
            <p className="text-xs text-muted">Sample layout for the mobile-friendly class picker.</p>
          </div>
          <CheckInStatusBadge label="Capacity Visible" tone="caution" />
        </div>
        <div className="space-y-3">
          <SessionListItem
            title="No-Gi Fundamentals"
            time="18:00 to 19:00"
            capacity="12 / 30"
          />
          <SessionListItem
            title="Kids Program"
            time="17:00 to 17:45"
            capacity="8 / 20"
          />
          <SessionListItem
            title="Open Mat"
            time="19:15 to 20:30"
            capacity="24 / 40"
          />
        </div>
      </Card>
    </div>
  );
}
