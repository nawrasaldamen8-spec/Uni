import { useEffect, useState } from 'react'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch } from '../../lib/api.js'
import { ENROLL_STATE, daysLabel, formatTime, stateLabel } from '../../lib/constants.js'

const STATE_OPTIONS = [
  { value: ENROLL_STATE.Enrolled, label: 'Enrolled' },
  { value: ENROLL_STATE.Completed, label: 'Completed' },
  { value: ENROLL_STATE.Dropped, label: 'Dropped' },
]

function normalizeStateValue(state) {
  if (typeof state === 'number') return state
  return ENROLL_STATE[state] ?? ENROLL_STATE.Enrolled
}

function isTransitionAllowed(fromState, toState) {
  if (fromState === ENROLL_STATE.Completed && toState === ENROLL_STATE.Dropped) return false
  if (fromState === ENROLL_STATE.Dropped && toState === ENROLL_STATE.Completed) return false
  return true
}

export function SectionStudentsPage({ section, onBack }) {
  const [students, setStudents] = useState([])
  const [grades, setGrades] = useState({})
  const [savingId, setSavingId] = useState(null)
  const [feedback, setFeedback] = useState({ error: '', success: '' })

  useEffect(() => {
    if (!section) return
    let ignore = false
    apiFetch(`/sections/${section.sectionId}/students`)
      .then((list) => {
        if (ignore) return
        const rows = list ?? []
        setStudents(rows)
        const map = {}
        for (const s of rows) {
          map[s.studentId] = s.grade != null ? String(s.grade) : ''
        }
        setGrades(map)
      })
      .catch((err) => {
        if (!ignore) setFeedback({ error: err.message, success: '' })
      })
    return () => {
      ignore = true
    }
  }, [section])

  async function handleStateChange(studentId, nextState) {
    setFeedback({ error: '', success: '' })
    setSavingId(studentId)
    try {
      await apiFetch(`/enrollments/${section.sectionId}/students/${studentId}/state`, {
        method: 'PUT',
        body: { state: Number(nextState) },
      })
      setStudents((prev) =>
        prev.map((s) => (s.studentId === studentId ? { ...s, state: Number(nextState) } : s))
      )
      setFeedback({ error: '', success: 'State updated.' })
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    } finally {
      setSavingId(null)
    }
  }

  async function handleSaveGrade(studentId) {
    const raw = grades[studentId]
    const num = Number(raw)
    if (raw === '' || !Number.isFinite(num) || num < 0 || num > 100) {
      setFeedback({ error: 'Grade must be between 0 and 100.', success: '' })
      return
    }
    setFeedback({ error: '', success: '' })
    setSavingId(studentId)
    try {
      await apiFetch(`/enrollments/${section.sectionId}/students/${studentId}/grade`, {
        method: 'PUT',
        body: { grade: num },
      })
      setStudents((prev) =>
        prev.map((s) => (s.studentId === studentId ? { ...s, grade: num } : s))
      )
      setFeedback({ error: '', success: 'Grade saved.' })
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    } finally {
      setSavingId(null)
    }
  }

  if (!section) return null

  return (
    <>
      <div>
        <button type="button" className="link-btn" onClick={onBack}>
          ← Back to Teaching Sections
        </button>
      </div>

      <section className="card card-accent profile-header">
        <div>
          <h1 className="page-title">{section.courseName} — Section {section.sectionNum}</h1>
          <div className="profile-badges" style={{ marginTop: '0.5rem' }}>
            <StatusBadge value={daysLabel(section.days)} />
            <span className="text-muted" style={{ fontSize: '0.85rem' }}>
              {formatTime(section.startTime)} - {formatTime(section.endTime)} • {section.enrolledCount} / {section.capacity}
            </span>
          </div>
        </div>
      </section>

      {feedback.error && <div className="alert alert-error" role="alert">{feedback.error}</div>}
      {feedback.success && <div className="alert alert-success" role="status">{feedback.success}</div>}

      <div className="table-wrap" tabIndex={0} role="region" aria-label="Section students">
        <table>
          <thead>
            <tr>
              <th scope="col">SName</th>
              <th scope="col">SNumber</th>
              <th scope="col">State ✎</th>
              <th scope="col">Grade ✎</th>
            </tr>
          </thead>
          <tbody>
            {students.length === 0 ? (
              <tr><td colSpan={4} className="empty-state">No students enrolled.</td></tr>
            ) : (
              students.map((st) => {
                const stateVal = normalizeStateValue(st.state)
                const isDropped = stateLabel(stateVal) === 'Dropped'
                const isBusy = savingId === st.studentId
                return (
                  <tr key={st.studentId}>
                    <td className="text-strong">{st.studentName}</td>
                    <td className="text-muted">{st.userNumber}</td>
                    <td>
                      <select
                        aria-label={`State for ${st.studentName}`}
                        value={stateVal}
                        disabled={isBusy}
                        style={{ maxWidth: '170px', minHeight: '36px' }}
                        onChange={(e) => handleStateChange(st.studentId, e.target.value)}
                      >
                        {STATE_OPTIONS.map((opt) => (
                          <option
                            key={opt.value}
                            value={opt.value}
                            disabled={!isTransitionAllowed(stateVal, opt.value)}
                          >
                            {opt.label}
                          </option>
                        ))}
                      </select>
                    </td>
                    <td>
                      <div className="inline-actions">
                        <input
                          type="number"
                          min={0}
                          max={100}
                          step="0.01"
                          aria-label={`Grade for ${st.studentName}`}
                          className="input-grade"
                          style={{ width: '104px' }}
                          disabled={isDropped || isBusy}
                          placeholder="—"
                          value={isDropped ? '' : (grades[st.studentId] ?? '')}
                          onChange={(e) =>
                            setGrades((prev) => ({ ...prev, [st.studentId]: e.target.value }))
                          }
                        />
                        {!isDropped && (
                          <button
                            type="button"
                            className="btn btn-soft btn-sm"
                            disabled={isBusy}
                            onClick={() => handleSaveGrade(st.studentId)}
                          >
                            Save
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                )
              })
            )}
          </tbody>
        </table>
      </div>
    </>
  )
}
