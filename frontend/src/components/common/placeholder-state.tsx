import { Card } from "@/components/ui/card";

type PlaceholderStateProps = {
  eyebrow: string;
  title: string;
  description: string;
};

export function PlaceholderState({
  eyebrow,
  title,
  description,
}: PlaceholderStateProps) {
  return (
    <Card className="space-y-4">
      <p className="text-xs font-semibold uppercase tracking-[0.28em] text-secondary">
        {eyebrow}
      </p>
      <div className="space-y-2">
        <h2 className="text-2xl font-semibold text-white">{title}</h2>
        <p className="max-w-2xl text-sm leading-7 text-slate-300">{description}</p>
      </div>
    </Card>
  );
}
