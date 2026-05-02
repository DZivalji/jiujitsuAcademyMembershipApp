import { siteConfig } from "@/lib/constants/site";
import {
  clearStoredSession,
  getAccessToken,
  getSessionSnapshot,
  setStoredSession,
} from "@/lib/auth/session";
import type { AuthSession, AuthUser } from "@/lib/auth/types";
import type {
  ApiErrorDetail,
  ApiErrorResponse,
  ApiResponse,
} from "@/lib/api/contracts";
import { mapApiErrorCodeToMessage } from "@/lib/api/error-messages";

export class ApiClientError extends Error {
  constructor(
    message: string,
    public readonly code: string,
    public readonly status: number,
    public readonly details: ApiErrorDetail[] = [],
  ) {
    super(message);
    this.name = "ApiClientError";
  }
}

type ApiRequestOptions = {
  method?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
  body?: unknown;
  headers?: HeadersInit;
  token?: string | null;
  cache?: RequestCache;
  retryOnAuthFailure?: boolean;
};

type RefreshResponse = {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  expiresAtUtc: string;
};

const authPathsWithoutRefreshRetry = new Set([
  "/auth/login",
  "/auth/logout",
  "/auth/refresh",
]);

let refreshSessionPromise: Promise<AuthSession> | null = null;

function normalizePath(path: string) {
  return path.startsWith("/") ? path : `/${path}`;
}

async function createApiClientError(response: Response) {
  let payload: ApiErrorResponse | null = null;

  try {
    payload = (await response.json()) as ApiErrorResponse;
  } catch {
    payload = null;
  }

  const code = payload?.error.code ?? "INTERNAL_SERVER_ERROR";
  const message = mapApiErrorCodeToMessage(code);

  return new ApiClientError(
    message,
    code,
    response.status,
    payload?.error.details ?? [],
  );
}

function buildHeaders(headers: HeadersInit | undefined, token: string | null) {
  return {
    "Content-Type": "application/json",
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...headers,
  };
}

async function performRequest(
  path: string,
  options: ApiRequestOptions,
  token: string | null,
) {
  return fetch(`${siteConfig.apiBaseUrl}${normalizePath(path)}`, {
    method: options.method ?? "GET",
    headers: buildHeaders(options.headers, token),
    body: options.body ? JSON.stringify(options.body) : undefined,
    cache: options.cache ?? "no-store",
    credentials: "include",
  });
}

function shouldAttemptSessionRefresh(path: string, options: ApiRequestOptions, token: string | null) {
  if (options.retryOnAuthFailure === false) {
    return false;
  }

  if (authPathsWithoutRefreshRetry.has(normalizePath(path))) {
    return false;
  }

  if (token) {
    return true;
  }

  return getSessionSnapshot() !== null;
}

function shouldClearSessionOnUnauthorized(path: string) {
  return !authPathsWithoutRefreshRetry.has(normalizePath(path));
}

async function loadCurrentUser(token: string) {
  const response = await performRequest(
    "/auth/me",
    {
      method: "GET",
      retryOnAuthFailure: false,
    },
    token,
  );

  if (!response.ok) {
    throw await createApiClientError(response);
  }

  const payload = (await response.json()) as ApiResponse<AuthUser>;
  return payload.data;
}

async function refreshAuthenticatedSession() {
  if (!refreshSessionPromise) {
    refreshSessionPromise = (async () => {
      const refreshResponse = await performRequest(
        "/auth/refresh",
        {
          method: "POST",
          retryOnAuthFailure: false,
        },
        null,
      );

      if (!refreshResponse.ok) {
        throw await createApiClientError(refreshResponse);
      }

      const refreshPayload = (await refreshResponse.json()) as ApiResponse<RefreshResponse>;
      const currentUser = await loadCurrentUser(refreshPayload.data.accessToken);
      const nextSession: AuthSession = {
        accessToken: refreshPayload.data.accessToken,
        tokenType: refreshPayload.data.tokenType,
        expiresAtUtc: refreshPayload.data.expiresAtUtc,
        user: currentUser,
      };

      setStoredSession(nextSession);

      return nextSession;
    })().finally(() => {
      refreshSessionPromise = null;
    });
  }

  return refreshSessionPromise;
}

export async function apiRequest<T>(
  path: string,
  options: ApiRequestOptions = {},
): Promise<ApiResponse<T>> {
  const token = options.token ?? getAccessToken();

  if (!token && shouldAttemptSessionRefresh(path, options, token)) {
    let refreshedSession: AuthSession;

    try {
      refreshedSession = await refreshAuthenticatedSession();
    } catch (error) {
      clearStoredSession();
      throw error;
    }

    const refreshedResponse = await performRequest(path, options, refreshedSession.accessToken);

    if (!refreshedResponse.ok) {
      if (refreshedResponse.status === 401 && shouldClearSessionOnUnauthorized(path)) {
        clearStoredSession();
      }

      throw await createApiClientError(refreshedResponse);
    }

    if (refreshedResponse.status === 204) {
      return { data: null as T };
    }

    return (await refreshedResponse.json()) as ApiResponse<T>;
  }

  const response = await performRequest(path, options, token);

  if (response.status === 401 && shouldAttemptSessionRefresh(path, options, token)) {
    let refreshedSession: AuthSession;

    try {
      refreshedSession = await refreshAuthenticatedSession();
    } catch (error) {
      clearStoredSession();
      throw error;
    }

    const retryResponse = await performRequest(
      path,
      {
        ...options,
        retryOnAuthFailure: false,
      },
      refreshedSession.accessToken,
    );

    if (!retryResponse.ok) {
      if (retryResponse.status === 401 && shouldClearSessionOnUnauthorized(path)) {
        clearStoredSession();
      }

      throw await createApiClientError(retryResponse);
    }

    if (retryResponse.status === 204) {
      return { data: null as T };
    }

    return (await retryResponse.json()) as ApiResponse<T>;
  }

  if (!response.ok) {
    if (response.status === 401 && shouldClearSessionOnUnauthorized(path)) {
      clearStoredSession();
    }

    throw await createApiClientError(response);
  }

  if (response.status === 204) {
    return { data: null as T };
  }

  return (await response.json()) as ApiResponse<T>;
}
