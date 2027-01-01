const BADGE_CLASS = {
  Enrolled: 'badge-tint',
  Completed: 'badge-success',
  Dropped: 'badge-danger',
  Planned: 'badge-accent',
  Student: 'badge-tint',
  Instructor: 'badge-info',
  Admin: 'badge-primary',
  SunMon: 'badge-tint',
  TueWed: 'badge-accent',
  Actual: 'badge-soft',
  Expected: 'badge-tint',
  Temp: 'badge-primary',
  Excluded: 'badge-muted',
}

export function StatusBadge({ value }) {
  const cls = BADGE_CLASS[value] ?? 'badge-soft'
  return <span className={`badge ${cls}`}>{value}</span>
}

export function UserIcon({ size = 22 }) {
  return (
    <svg width={size} height={size} viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
      <circle cx="12" cy="8" r="4" />
      <path d="M4 20c0-4 3.6-6.5 8-6.5s8 2.5 8 6.5" />
    </svg>
  )
}
