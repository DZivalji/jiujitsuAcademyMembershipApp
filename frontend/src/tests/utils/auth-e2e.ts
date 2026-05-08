import type { Page } from "@playwright/test";
import { expect } from "@playwright/test";

export const loginHeading = "Sign in to the academy workspace";

export const defaultAdminCredentials = {
  email: process.env.E2E_ADMIN_EMAIL ?? "admin@example.com",
  password: process.env.E2E_ADMIN_PASSWORD ?? "Secret123!",
};

export async function loginWithSeededAdmin(
  page: Page,
  credentials = defaultAdminCredentials,
) {
  await page.getByLabel("Email").fill(credentials.email);
  await page.getByLabel("Password").fill(credentials.password);
  await page.getByRole("button", { name: "Sign In" }).click();

  await expect(page).toHaveURL(/\/admin\/dashboard$/);
}
