import { expect, test } from "@playwright/test";
import {
  defaultAdminCredentials,
  loginHeading,
  loginWithSeededAdmin,
} from "@/tests/utils/auth-e2e";

test.describe("admin auth smoke", () => {
  test("redirects unauthenticated admin navigation to login", async ({ page }) => {
    await page.goto("/admin/dashboard");

    await expect(page).toHaveURL(/\/login$/);
    await expect(
      page.getByRole("heading", { name: loginHeading }),
    ).toBeVisible();
  });

  test("allows the seeded admin to sign in and reach the dashboard", async ({
    page,
  }) => {
    await page.goto("/login");

    await loginWithSeededAdmin(page, defaultAdminCredentials);

    await expect(page).toHaveURL(/\/admin\/dashboard$/);
    await expect(
      page.getByRole("heading", {
        name: "A clear starting point for operational visibility",
      }),
    ).toBeVisible();
    await expect(page.getByText("Admin User")).toBeVisible();
  });
});
