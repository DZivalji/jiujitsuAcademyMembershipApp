import { render, screen, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { AdminAuthGuard } from "./admin-auth-guard";

const {
  bootstrapSessionMock,
  clearStoredSessionMock,
  getStoredSessionMock,
  refreshMock,
  replaceMock,
  subscribeToSessionChangesMock,
} = vi.hoisted(() => ({
  bootstrapSessionMock: vi.fn(),
  clearStoredSessionMock: vi.fn(),
  getStoredSessionMock: vi.fn(),
  refreshMock: vi.fn(),
  replaceMock: vi.fn(),
  subscribeToSessionChangesMock: vi.fn(),
}));

vi.mock("next/navigation", () => ({
  useRouter: () => ({
    refresh: refreshMock,
    replace: replaceMock,
  }),
}));

vi.mock("@/lib/auth/auth-api", () => ({
  bootstrapSession: bootstrapSessionMock,
}));

vi.mock("@/lib/auth/session", () => ({
  clearStoredSession: clearStoredSessionMock,
  getStoredSession: getStoredSessionMock,
  subscribeToSessionChanges: subscribeToSessionChangesMock,
}));

describe("AdminAuthGuard", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    bootstrapSessionMock.mockRejectedValue(new Error("Session refresh failed."));
    getStoredSessionMock.mockReturnValue(null);
    subscribeToSessionChangesMock.mockImplementation(() => () => {});
  });

  it("redirects unauthenticated visitors back to login when session bootstrap fails", async () => {
    render(
      <AdminAuthGuard>
        <div>Protected workspace</div>
      </AdminAuthGuard>,
    );

    expect(
      screen.getByRole("heading", { name: "Checking your admin session..." }),
    ).toBeInTheDocument();

    await waitFor(() => {
      expect(clearStoredSessionMock).toHaveBeenCalled();
      expect(replaceMock).toHaveBeenCalledWith("/login");
      expect(refreshMock).toHaveBeenCalled();
    });

    expect(screen.queryByText("Protected workspace")).not.toBeInTheDocument();
  });
});
