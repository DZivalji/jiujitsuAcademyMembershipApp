import type { FieldValues, Path, UseFormSetError } from "react-hook-form";
import { ApiClientError } from "@/lib/api/client";

export function applyApiValidationErrors<TFieldValues extends FieldValues>(
  error: unknown,
  setError: UseFormSetError<TFieldValues>,
) {
  if (!(error instanceof ApiClientError) || error.code !== "VALIDATION_ERROR") {
    return false;
  }

  error.details.forEach((detail) => {
    if (!detail.field) {
      return;
    }

    setError(detail.field as Path<TFieldValues>, {
      type: "server",
      message: detail.message,
    });
  });

  return error.details.length > 0;
}
