import type { AuthSession } from "@/lib/auth/types";

type SessionListener = (session: AuthSession | null) => void;

let currentSession: AuthSession | null = null;
const sessionListeners = new Set<SessionListener>();

export function getSessionSnapshot(): AuthSession | null {
  return currentSession;
}

export function getStoredSession(): AuthSession | null {
  if (currentSession && isSessionExpired(currentSession)) {
    currentSession = null;
  }

  return currentSession;
}

export function setStoredSession(session: AuthSession) {
  currentSession = session;
  notifySessionListeners();
}

export function clearStoredSession() {
  currentSession = null;
  notifySessionListeners();
}

export function subscribeToSessionChanges(listener: SessionListener) {
  sessionListeners.add(listener);

  return () => {
    sessionListeners.delete(listener);
  };
}

export function getAccessToken() {
  const storedSession = getStoredSession();

  if (!storedSession || isSessionExpired(storedSession)) {
    return null;
  }

  return storedSession.accessToken;
}

export function isSessionExpired(session: AuthSession) {
  return Date.now() >= new Date(session.expiresAtUtc).getTime();
}

function notifySessionListeners() {
  const session = getStoredSession();

  for (const listener of sessionListeners) {
    listener(session);
  }
}
