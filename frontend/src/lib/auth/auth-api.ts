import { apiRequest } from "@/lib/api/client";
import { clearStoredSession, getStoredSession, setStoredSession } from "@/lib/auth/session";
import type { AuthUser } from "@/lib/auth/types";
import type { AuthSession } from "@/lib/auth/types";

export type LoginRequest = {
  email: string;
  password: string;
};

export type LoginResponse = {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  expiresAtUtc: string;
  user: AuthUser;
};

export async function loginWithPassword(payload: LoginRequest) {
  const response = await apiRequest<LoginResponse>("/auth/login", {
    method: "POST",
    body: payload,
  });

  return response.data;
}

export type RefreshResponse = {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  expiresAtUtc: string;
};

export async function refreshSession() {
  const response = await apiRequest<RefreshResponse>("/auth/refresh", {
    method: "POST",
  });

  return response.data;
}

export async function logoutSession() {
  const response = await apiRequest<{ loggedOut: boolean }>("/auth/logout", {
    method: "POST",
  });

  return response.data;
}

export async function getCurrentUser(token?: string | null) {
  const response = await apiRequest<AuthUser>("/auth/me", {
    method: "GET",
    token,
  });

  return response.data;
}

export async function bootstrapSession() {
  const existingSession = getStoredSession();

  if (existingSession) {
    return existingSession;
  }

  const refreshedSession = await refreshSession();
  const currentUser = await getCurrentUser(refreshedSession.accessToken);
  const nextSession: AuthSession = {
    accessToken: refreshedSession.accessToken,
    tokenType: refreshedSession.tokenType,
    expiresAtUtc: refreshedSession.expiresAtUtc,
    user: currentUser,
  };

  setStoredSession(nextSession);

  return nextSession;
}

export async function logoutAndClearSession() {
  try {
    await logoutSession();
  } finally {
    clearStoredSession();
  }
}
