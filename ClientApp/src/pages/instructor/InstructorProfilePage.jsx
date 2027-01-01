import { useEffect, useState } from 'react'
import { ProfileHeader } from '../../components/ProfileHeader.jsx'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch } from '../../lib/api.js'
import { daysLabel, formatTime } from '../../lib/constants.js'

export function InstructorProfilePage({ onOpenSection }) {
  const [data, setData] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    let ignore = false
    apiFetch('/users/instructor/profile')
      .then((res) => {
        if (!ignore) setData(res)
      })
      .catch((err) => {
        if (!ignore) setError(err.message)
      })
    return () => {
      ignore = true
    }
  }, [])

  if (error) return <div className="alert alert-error" role="alert">{error}</div>
  if (!data) return <div className="text-muted">Loading...</div>

  const sections = data.sections ?? []

  return (
    <>
      <ProfileHeader profile={data.profile} />

      <h2 className="section-title">My Teaching Sections</h2>

      <div className="table-wrap" tabIndex={0} role="region" aria-label="My teaching sections">
        <table>
          <thead>
            <tr>
              <th scope="col">CName</th>
              <th scope="col">CTime</th>
              <th scope="col" className="text-center">SNumber</th>
              <th scope="col" className="text-center">Capacity</th>
            </tr>
          </thead>
          <tbody>
            {sections.length === 0 ? (
              <tr><td colSpan={4} className="empty-state">No sections assigned.</td></tr>
            ) : (
              sections.map((sec, idx) => (
                <tr key={sec.sectionId}>
                  <td className="text-strong">{sec.courseName}</td>
                  <td>
                    <span className="cell-time">
                      <span>{formatTime(sec.startTime)} - {formatTime(sec.endTime)}</span>
                      <StatusBadge value={daysLabel(sec.days)} />
                    </span>
                  </td>
                  <td className="text-center text-strong">{sec.sectionNum}</td>
                  <td className="text-center">
                    <button
                      type="button"
                      className={`btn btn-sm ${idx === 0 ? 'btn-primary' : 'btn-soft'}`}
                      onClick={() => onOpenSection(sec)}
                    >
                      {sec.enrolledCount} / {sec.capacity} →
                    </button>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </>
  )
}
