type SessionListItemProps = {
  title: string;
  time: string;
  capacity: string;
};

export function SessionListItem({
  title,
  time,
  capacity,
}: SessionListItemProps) {
  return (
    <div className="flex items-center justify-between rounded-2xl border border-white/10 bg-white/4 px-4 py-3">
      <div>
        <p className="text-sm font-semibold text-white">{title}</p>
        <p className="text-xs text-slate-400">{time}</p>
      </div>
      <p className="text-xs uppercase tracking-[0.24em] text-muted">{capacity}</p>
    </div>
  );
}
