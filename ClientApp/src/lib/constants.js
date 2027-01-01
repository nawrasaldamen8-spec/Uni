export const ROLE = {
  Admin: 0,
  Student: 1,
  Instructor: 2,
}

export const DAYS = {
  SunMon: 0,
  TueWed: 1,
}

export const ENROLL_STATE = {
  Enrolled: 0,
  Completed: 1,
  Dropped: 2,
}

const ROLE_NAMES = ['Admin', 'Student', 'Instructor']
const DAYS_NAMES = ['SunMon', 'TueWed']
const STATE_NAMES = ['Enrolled', 'Completed', 'Dropped']

export function roleLabel(role) {
  if (typeof role === 'string') return role
  return ROLE_NAMES[role] ?? 'User'
}

export function daysLabel(days) {
  if (typeof days === 'string') return days
  return DAYS_NAMES[days] ?? 'SunMon'
}

export function stateLabel(state) {
  if (typeof state === 'string') return state
  return STATE_NAMES[state] ?? 'Enrolled'
}

export function formatTime(timeStr) {
  if (!timeStr) return ''
  return String(timeStr).slice(0, 5)
}

export function toApiTime(timeStr) {
  return timeStr.length === 5 ? `${timeStr}:00` : timeStr
}

export function formatGrade(grade) {
  return grade == null ? '—' : Number(grade).toFixed(2)
}
