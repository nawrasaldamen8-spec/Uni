import { useEffect, useState } from 'react'
import { ProfileHeader } from '../../components/ProfileHeader.jsx'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch } from '../../lib/api.js'
import { daysLabel, formatGrade, formatTime, stateLabel } from '../../lib/constants.js'

export function StudentProfilePage() {
  const [data, setData] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    let ignore = false
    apiFetch('/users/student/profile')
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

  const enrollments = data.enrollments ?? []
  const enrolledCount = enrollments.filter((e) => stateLabel(e.state) === 'Enrolled').length
  const completedCount = enrollments.filter((e) => stateLabel(e.state) === 'Completed').length
  const droppedCount = enrollments.filter((e) => stateLabel(e.state) === 'Dropped').length
  const graded = enrollments.filter((e) => stateLabel(e.state) !== 'Dropped' && e.grade != null)
  const avg = graded.length
    ? `${(graded.reduce((sum, e) => sum + Number(e.grade), 0) / graded.length).toFixed(2)}%`
    : '—'

  return (
    <>
      <ProfileHeader profile={data.profile} />

      <h2 className="section-title">My Enrolled Courses</h2>

      <div className="table-wrap" tabIndex={0} role="region" aria-label="My enrolled courses">
        <table>
          <thead>
            <tr>
              <th scope="col">CName</th>
              <th scope="col">CTime</th>
              <th scope="col">IName</th>
              <th scope="col" className="text-center">SNumber</th>
              <th scope="col" className="text-center">State</th>
              <th scope="col" className="text-center">Grade</th>
            </tr>
          </thead>
          <tbody>
            {enrollments.length === 0 ? (
              <tr><td colSpan={6} className="empty-state">No courses yet.</td></tr>
            ) : (
              enrollments.map((row) => (
                <tr key={row.sectionId}>
                  <td className="text-strong">{row.courseName}</td>
                  <td>
                    <span className="cell-time">
                      <span>{formatTime(row.startTime)} - {formatTime(row.endTime)}</span>
                      <StatusBadge value={daysLabel(row.days)} />
                    </span>
                  </td>
                  <td className="text-muted">{row.instructorName}</td>
                  <td className="text-center text-strong">{row.sectionNum}</td>
                  <td className="text-center"><StatusBadge value={stateLabel(row.state)} /></td>
                  <td className={`text-center ${row.grade == null ? 'text-light' : 'text-primary'}`}>
                    {formatGrade(row.grade)}
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      <section className="stats-strip" aria-label="Enrollment summary">
        <div className="stat-item">
          <div className="stat-label">Enrolled</div>
          <div className="stat-value">{enrolledCount} {enrolledCount === 1 ? 'Course' : 'Courses'}</div>
        </div>
        <div className="stat-item">
          <div className="stat-label">Completed</div>
          <div className="stat-value">{completedCount} {completedCount === 1 ? 'Course' : 'Courses'}</div>
        </div>
        <div className="stat-item">
          <div className="stat-label">Dropped</div>
          <div className="stat-value">{droppedCount} {droppedCount === 1 ? 'Course' : 'Courses'}</div>
        </div>
        <div className="stat-item">
          <div className="stat-label">Average</div>
          <div className="stat-value">{avg}</div>
        </div>
      </section>
    </>
  )
}
