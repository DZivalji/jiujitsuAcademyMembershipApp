import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { ApiClientError } from "@/lib/api/client";
import { LoginPanel } from "./login-panel";

const {
  bootstrapSessionMock,
  getStoredSessionMock,
  loginWithPasswordMock,
  pushMock,
  refreshMock,
  replaceMock,
  setStoredSessionMock,
} = vi.hoisted(() => ({
  bootstrapSessionMock: vi.fn(),
  getStoredSessionMock: vi.fn(),
  loginWithPasswordMock: vi.fn(),
  pushMock: vi.fn(),
  refreshMock: vi.fn(),
  replaceMock: vi.fn(),
  setStoredSessionMock: vi.fn(),
}));

vi.mock("next/link", () => ({
  default: ({
    children,
    href,
    ...props
  }: {
    children: React.ReactNode;
    href: string;
  }) => (
    <a href={href} {...props}>
      {children}
    </a>
  ),
}));

vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: pushMock,
    refresh: refreshMock,
    replace: replaceMock,
  }),
}));

vi.mock("@/lib/auth/auth-api", () => ({
  bootstrapSession: bootstrapSessionMock,
  loginWithPassword: loginWithPasswordMock,
}));

vi.mock("@/lib/auth/session", () => ({
  getStoredSession: getStoredSessionMock,
  setStoredSession: setStoredSessionMock,
}));

describe("LoginPanel", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    bootstrapSessionMock.mockRejectedValue(new Error("No refresh cookie available."));
    getStoredSessionMock.mockReturnValue(null);
  });

  it("shows client-side validation feedback before calling the auth API", async () => {
    const user = userEvent.setup();

    render(<LoginPanel />);

    await user.click(screen.getByRole("button", { name: "Sign In" }));

    expect(await screen.findByText("Enter a valid email address.")).toBeInTheDocument();
    expect(
      await screen.findByText("Password must be at least 8 characters long."),
    ).toBeInTheDocument();
    expect(loginWithPasswordMock).not.toHaveBeenCalled();
  });

  it("shows a mapped API error message when sign-in fails", async () => {
    const user = userEvent.setup();
    loginWithPasswordMock.mockRejectedValue(
      new ApiClientError(
        "The email or password is incorrect.",
        "INVALID_CREDENTIALS",
        401,
      ),
    );

    render(<LoginPanel />);

    await user.type(screen.getByPlaceholderText("admin@academy.local"), "admin@example.com");
    await user.type(screen.getByPlaceholderText("Enter your password"), "Secret123!");
    await user.click(screen.getByRole("button", { name: "Sign In" }));

    await waitFor(() => {
      expect(loginWithPasswordMock).toHaveBeenCalledWith({
        email: "admin@example.com",
        password: "Secret123!",
      });
    });

    expect(await screen.findByText("Sign-In Status")).toBeInTheDocument();
    expect(screen.getByText("The email or password is incorrect.")).toBeInTheDocument();
    expect(setStoredSessionMock).not.toHaveBeenCalled();
  });
});
