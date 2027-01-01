import { useEffect, useState } from 'react'
import { apiFetch } from '../../lib/api.js'
import { daysLabel, formatTime } from '../../lib/constants.js'
import './student.css'

const DAY_COLUMNS = [
  { label: 'Sunday', group: 'SunMon' },
  { label: 'Monday', group: 'SunMon' },
  { label: 'Tuesday', group: 'TueWed' },
  { label: 'Wednesday', group: 'TueWed' },
]

export function StudentSchedulePage() {
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let ignore = false
    apiFetch('/users/student/schedule')
      .then((res) => {
        if (!ignore) setItems(res ?? [])
      })
      .catch((err) => {
        if (!ignore) setError(err.message)
      })
      .finally(() => {
        if (!ignore) setLoading(false)
      })
    return () => {
      ignore = true
    }
  }, [])

  if (error) return <div className="alert alert-error" role="alert">{error}</div>
  if (loading) return <div className="text-muted">Loading...</div>

  const slots = Array.from(
    new Map(
      items.map((i) => {
        const key = `${formatTime(i.startTime)} – ${formatTime(i.endTime)}`
        return [key, { key, start: formatTime(i.startTime) }]
      })
    ).values()
  ).sort((a, b) => a.start.localeCompare(b.start))

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">Weekly Schedule</h1>
        <div className="schedule-legend">
          <span className="badge badge-tint">SunMon</span>
          <span className="badge badge-accent">TueWed</span>
        </div>
      </div>

      {slots.length === 0 ? (
        <div className="card empty-state">No active scheduled courses.</div>
      ) : (
        <div className="table-wrap" tabIndex={0} role="region" aria-label="Weekly schedule">
          <table className="schedule-table">
            <thead>
              <tr>
                <th scope="col" className="corner-cell">
                  <span className="corner-day">Day</span>
                  <span className="corner-time">Time</span>
                </th>
                {DAY_COLUMNS.map((d) => (
                  <th key={d.label} scope="col" className="text-center">{d.label}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {slots.map((slot) => (
                <tr key={slot.key}>
                  <th scope="row" className="schedule-time">{slot.key}</th>
                  {DAY_COLUMNS.map((d) => {
                    const match = items.find(
                      (i) =>
                        `${formatTime(i.startTime)} – ${formatTime(i.endTime)}` === slot.key &&
                        daysLabel(i.days) === d.group
                    )
                    return (
                      <td key={d.label} className="schedule-cell">
                        {match && (
                          <div className={`schedule-block ${d.group === 'TueWed' ? 'tuewed' : ''}`}>
                            <div className="schedule-block-name">{match.courseName}</div>
                            <div className="schedule-block-meta">Section {match.sectionNum}</div>
                            <div className="schedule-block-inst">{match.instructorName}</div>
                          </div>
                        )}
                      </td>
                    )
                  })}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  )
}
