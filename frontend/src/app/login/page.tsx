import { BrandMark } from "@/components/common/brand-mark";
import { PublicHero } from "@/components/common/public-hero";
import { LoginPanel } from "@/features/auth/components/login-panel";

export default function LoginPage() {
  return (
    <main className="page-shell flex min-h-screen flex-col gap-10 py-8 lg:py-10">
      <BrandMark />
      <div className="grid flex-1 gap-8 lg:grid-cols-[1.1fr_0.9fr] lg:items-center">
        <PublicHero />
        <div className="flex justify-end">
          <LoginPanel />
        </div>
      </div>
    </main>
  );
}
