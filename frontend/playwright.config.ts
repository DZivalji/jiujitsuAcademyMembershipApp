import path from "node:path";
import { defineConfig, devices } from "@playwright/test";

const repoRoot = path.resolve(__dirname, "..");
const frontendRoot = __dirname;
const frontendBaseUrl = process.env.PLAYWRIGHT_BASE_URL ?? "http://localhost:3000";
const backendBaseUrl =
  process.env.PLAYWRIGHT_API_BASE_URL ?? "http://localhost:5044/api";

export default defineConfig({
  testDir: "./src/tests/e2e",
  fullyParallel: false,
  timeout: 30_000,
  expect: {
    timeout: 5_000,
  },
  reporter: "list",
  use: {
    baseURL: frontendBaseUrl,
    trace: "on-first-retry",
    screenshot: "only-on-failure",
    video: "retain-on-failure",
  },
  webServer: process.env.PLAYWRIGHT_SKIP_WEBSERVER
    ? undefined
    : [
        {
          command:
            "dotnet run --project backend/src/Api/JiuJitsuAcademyMembershipApp.Api.csproj",
          url: `${backendBaseUrl}/health`,
          cwd: repoRoot,
          reuseExistingServer: !process.env.CI,
          timeout: 120_000,
          env: {
            ASPNETCORE_ENVIRONMENT: "Development",
          },
        },
        {
          command: "npm run dev",
          url: frontendBaseUrl,
          cwd: frontendRoot,
          reuseExistingServer: !process.env.CI,
          timeout: 120_000,
          env: {
            NEXT_PUBLIC_API_BASE_URL: backendBaseUrl,
            PORT: "3000",
          },
        },
      ],
  projects: [
    {
      name: "chromium",
      use: {
        ...devices["Desktop Chrome"],
      },
    },
  ],
});
