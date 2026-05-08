import net from "node:net";

const shouldSkipCheck =
  process.env.PLAYWRIGHT_SKIP_WEBSERVER === "1" ||
  process.env.PLAYWRIGHT_SKIP_PREREQ_CHECK === "1";

if (shouldSkipCheck) {
  process.exit(0);
}

const host = process.env.PLAYWRIGHT_DB_HOST ?? "127.0.0.1";
const port = Number(process.env.PLAYWRIGHT_DB_PORT ?? "5432");

try {
  await ensurePortIsReachable(host, port);
} catch {
  console.error(
    [
      `Playwright auth smoke tests need PostgreSQL reachable at ${host}:${port}.`,
      "Start it with .\\backend\\scripts\\start-postgres.ps1, run the backend migrations, and retry.",
      "If you already have frontend and backend services running yourself, set PLAYWRIGHT_SKIP_WEBSERVER=1 to reuse them.",
    ].join("\n"),
  );
  process.exit(1);
}

function ensurePortIsReachable(connectionHost, connectionPort) {
  return new Promise((resolve, reject) => {
    const socket = new net.Socket();

    socket.setTimeout(2_000);
    socket.once("connect", () => {
      socket.destroy();
      resolve();
    });
    socket.once("timeout", () => {
      socket.destroy();
      reject(new Error("Connection timed out."));
    });
    socket.once("error", (error) => {
      socket.destroy();
      reject(error);
    });

    socket.connect(connectionPort, connectionHost);
  });
}
