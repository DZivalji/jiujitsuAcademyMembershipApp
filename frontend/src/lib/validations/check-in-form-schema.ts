import { z } from "zod";

export const checkInFormSchema = z.object({
  sessionId: z
    .string()
    .min(1, "Select a session before submitting.")
    .max(120, "Session identifier is too long."),
  pin: z
    .string()
    .regex(/^\d{4}$/, "PIN must be exactly 4 numeric digits."),
});

export type CheckInFormValues = z.infer<typeof checkInFormSchema>;
