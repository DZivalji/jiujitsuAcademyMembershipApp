const apiErrorMessages: Record<string, string> = {
  VALIDATION_ERROR: "Please review the highlighted fields and try again.",
  UNAUTHORIZED: "Sign in is required to continue.",
  FORBIDDEN: "You do not have permission to access this area.",
  INVALID_CREDENTIALS: "The email or password is incorrect.",
  ACCOUNT_DISABLED: "This admin account is disabled.",
  INVALID_REFRESH_TOKEN: "Your session has expired. Please sign in again.",
  NOT_FOUND: "The requested record could not be found.",
  DUPLICATE_CHECKIN: "This member has already checked in for the selected session.",
  INVALID_PIN: "Check-in failed. Verify the PIN and try again.",
  MEMBERSHIP_EXPIRED: "This member's membership is expired.",
  MEMBERSHIP_PAUSED: "This membership is currently paused.",
  SESSION_CLOSED: "This session is no longer accepting check-ins.",
  MEMBER_SUSPENDED: "This member is suspended and cannot be checked in.",
  INTERNAL_SERVER_ERROR: "Something went wrong on the server. Please try again.",
};

export function mapApiErrorCodeToMessage(code?: string | null) {
  if (!code) {
    return "Something went wrong. Please try again.";
  }

  return apiErrorMessages[code] ?? "Something went wrong. Please try again.";
}
