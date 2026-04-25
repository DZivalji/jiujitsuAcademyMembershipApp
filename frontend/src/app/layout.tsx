import type { Metadata } from "next";
import "./globals.css";
import "@/styles/theme.css";

export const metadata: Metadata = {
  title: {
    default: "Jiu Jitsu Academy Membership App",
    template: "%s | Jiu Jitsu Academy Membership App",
  },
  description:
    "Frontend foundation for academy admin workflows, membership management, and fast member check-in.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en" className="h-full scroll-smooth">
      <body className="min-h-full bg-background text-foreground antialiased">
        {children}
      </body>
    </html>
  );
}
