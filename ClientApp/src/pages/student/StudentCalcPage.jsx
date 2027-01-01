import { useEffect, useState } from 'react'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch } from '../../lib/api.js'
import { stateLabel } from '../../lib/constants.js'
import './student.css'

function parseValidGrade(raw) {
  if (raw === '' || raw === null || raw === undefined) return null
  const num = Number(raw)
  if (!Number.isFinite(num) || num < 0 || num > 100) return null
  return num
}

function calcAverage(values) {
  if (values.length === 0) return null
  return values.reduce((sum, v) => sum + v, 0) / values.length
}

export function StudentCalcPage() {
  const [summary, setSummary] = useState(null)
  const [expected, setExpected] = useState({})
  const [tempCourses, setTempCourses] = useState([])
  const [tempName, setTempName] = useState('')
  const [tempGrade, setTempGrade] = useState('')
  const [target, setTarget] = useState('90')
  const [error, setError] = useState('')

  useEffect(() => {
    let ignore = false
    apiFetch('/users/student/grades')
      .then((res) => {
        if (!ignore) setSummary(res)
      })
      .catch((err) => {
        if (!ignore) setError(err.message)
      })
    return () => {
      ignore = true
    }
  }, [])

  function handleReset() {
    setExpected({})
    setTempCourses([])
    setTempName('')
    setTempGrade('')
  }

  function handleAddTemp(e) {
    e.preventDefault()
    const grade = parseValidGrade(tempGrade)
    if (!tempName.trim() || grade === null) return
    setTempCourses((prev) => [
      ...prev,
      { id: crypto.randomUUID(), name: tempName.trim(), grade: String(grade) },
    ])
    setTempName('')
    setTempGrade('')
  }

  if (error) return <div className="alert alert-error" role="alert">{error}</div>
  if (!summary) return <div className="text-muted">Loading...</div>

  const realCourses = summary.courses ?? []
  const actualAvg = summary.average != null ? Number(summary.average) : null

  const projectedGrades = []
  let completedCount = 0
  let enrolledCount = 0
  let droppedCount = 0

  realCourses.forEach((c, index) => {
    const rowKey = `${c.courseName}__${index}`
    const st = stateLabel(c.state)
    if (st === 'Completed') completedCount++
    else if (st === 'Enrolled') enrolledCount++
    else if (st === 'Dropped') {
      droppedCount++
      return
    }

    const override = parseValidGrade(expected[rowKey])
    if (override !== null) projectedGrades.push(override)
    else if (c.grade != null) projectedGrades.push(Number(c.grade))
  })

  for (const t of tempCourses) {
    const g = parseValidGrade(t.grade)
    if (g !== null) projectedGrades.push(g)
  }

  const projectedAvg = calcAverage(projectedGrades)
  const delta = projectedAvg !== null && actualAvg !== null ? projectedAvg - actualAvg : null
  const targetNum = parseValidGrade(target)
  const neededNext =
    targetNum !== null && projectedGrades.length > 0
      ? targetNum * (projectedGrades.length + 1) - projectedGrades.reduce((s, v) => s + v, 0)
      : null

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">GPA / Grade Calculator</h1>
        <button type="button" className="btn btn-outline" onClick={handleReset}>
          Reset to Actual
        </button>
      </div>

      <div className="calc-grid">
        <section className="card card-flush" aria-label="Grade calculator">
          <div className="table-wrap" style={{ border: 'none', boxShadow: 'none', borderRadius: 0 }}>
            <table>
              <thead>
                <tr>
                  <th scope="col">Course</th>
                  <th scope="col" className="text-center">Grade (0–100)</th>
                  <th scope="col" className="text-center">State</th>
                  <th scope="col" className="text-center">Source</th>
                  <th scope="col" className="text-center" aria-label="Actions" />
                </tr>
              </thead>
              <tbody>
                {realCourses.map((c, index) => {
                  const rowKey = `${c.courseName}__${index}`
                  const st = stateLabel(c.state)
                  const isDropped = st === 'Dropped'
                  const isExpected = !isDropped && c.grade == null
                  const value = isExpected ? (expected[rowKey] ?? '') : (c.grade != null ? Number(c.grade).toFixed(2) : '')
                  const source = isDropped ? 'Excluded' : isExpected ? 'Expected' : 'Actual'

                  return (
                    <tr key={rowKey} className={isDropped ? 'calc-row-dropped' : ''}>
                      <td className="text-strong">{c.courseName}</td>
                      <td className="text-center">
                        {isDropped ? (
                          <span>—</span>
                        ) : (
                          <input
                            type="number"
                            min={0}
                            max={100}
                            step="0.01"
                            aria-label={`${c.courseName} grade`}
                            className={`input-grade ${isExpected ? '' : 'input-grade-actual'}`}
                            readOnly={!isExpected}
                            placeholder="—"
                            value={value}
                            onChange={(e) =>
                              setExpected((prev) => ({ ...prev, [rowKey]: e.target.value }))
                            }
                          />
                        )}
                      </td>
                      <td className="text-center"><StatusBadge value={st} /></td>
                      <td className="text-center"><StatusBadge value={source} /></td>
                      <td className="text-center">
                        {isExpected && expected[rowKey] && (
                          <button
                            type="button"
                            className="btn btn-soft icon-btn"
                            aria-label={`Clear ${c.courseName}`}
                            onClick={() =>
                              setExpected((prev) => {
                                const next = { ...prev }
                                delete next[rowKey]
                                return next
                              })
                            }
                          >
                            ↺
                          </button>
                        )}
                      </td>
                    </tr>
                  )
                })}

                {tempCourses.map((t) => (
                  <tr key={t.id} className="calc-row-temp">
                    <td className="text-strong">{t.name}</td>
                    <td className="text-center">
                      <input
                        type="number"
                        min={0}
                        max={100}
                        step="0.01"
                        aria-label={`${t.name} grade`}
                        className="input-grade"
                        value={t.grade}
                        onChange={(e) =>
                          setTempCourses((prev) =>
                            prev.map((row) => (row.id === t.id ? { ...row, grade: e.target.value } : row))
                          )
                        }
                      />
                    </td>
                    <td className="text-center"><StatusBadge value="Planned" /></td>
                    <td className="text-center"><StatusBadge value="Temp" /></td>
                    <td className="text-center">
                      <button
                        type="button"
                        className="btn btn-danger icon-btn"
                        aria-label={`Remove ${t.name}`}
                        onClick={() => setTempCourses((prev) => prev.filter((row) => row.id !== t.id))}
                      >
                        ×
                      </button>
                    </td>
                  </tr>
                ))}

                {realCourses.length === 0 && tempCourses.length === 0 && (
                  <tr><td colSpan={5} className="empty-state">No courses yet.</td></tr>
                )}
              </tbody>
            </table>
          </div>

          <div className="add-course-bar">
            <span className="stat-label" style={{ color: 'var(--primary)' }}>Add Course</span>
            <form className="add-course-form" onSubmit={handleAddTemp}>
              <input
                type="text"
                placeholder="Course name"
                aria-label="Temporary course name"
                required
                value={tempName}
                onChange={(e) => setTempName(e.target.value)}
              />
              <input
                type="number"
                min={0}
                max={100}
                step="0.01"
                placeholder="Grade (0–100)"
                aria-label="Temporary course grade"
                required
                value={tempGrade}
                onChange={(e) => setTempGrade(e.target.value)}
              />
              <button type="submit" className="btn btn-primary">+ Add Course</button>
            </form>
          </div>
        </section>

        <aside className="calc-summary" aria-label="Average summary">
          <div className="hero-avg">
            <div className="hero-avg-label">PROJECTED AVERAGE</div>
            <div className="hero-avg-value">
              {projectedAvg !== null ? `${projectedAvg.toFixed(2)}%` : '—'}
            </div>
            {delta !== null && (
              <span className="badge badge-tint">
                {delta >= 0 ? `▲ +${delta.toFixed(2)}%` : `▼ ${delta.toFixed(2)}%`} vs actual
              </span>
            )}
          </div>

          <div className="card">
            <div className="stat-label" style={{ color: 'var(--primary)', marginBottom: '0.85rem' }}>
              ACTUAL VS PROJECTED
            </div>

            <div className="compare-row">
              <span className="text-muted">Current Actual</span>
              <span>{actualAvg !== null ? `${actualAvg.toFixed(2)}%` : '—'}</span>
            </div>
            <div className="bar-track">
              <div className="bar-fill-actual" style={{ width: `${Math.min(100, actualAvg ?? 0)}%` }} />
            </div>

            <div className="compare-row">
              <span className="text-primary">Projected</span>
              <span style={{ color: 'var(--primary)' }}>
                {projectedAvg !== null ? `${projectedAvg.toFixed(2)}%` : '—'}
              </span>
            </div>
            <div className="bar-track">
              <div className="bar-fill-proj" style={{ width: `${Math.min(100, projectedAvg ?? 0)}%` }} />
            </div>

            <div className="mini-counts">
              <div>
                <div className="mini-count-num">{completedCount}</div>
                <div className="mini-count-label">Completed</div>
              </div>
              <div>
                <div className="mini-count-num">{enrolledCount}</div>
                <div className="mini-count-label">Enrolled</div>
              </div>
              <div>
                <div className="mini-count-num">{droppedCount}</div>
                <div className="mini-count-label">Dropped</div>
              </div>
              <div>
                <div className="mini-count-num" style={{ color: 'var(--primary)' }}>{tempCourses.length}</div>
                <div className="mini-count-label">Temp</div>
              </div>
            </div>
          </div>

          <div className="goal-card">
            <div className="stat-label" style={{ color: 'var(--primary)' }}>GOAL CHECK</div>
            <div className="goal-row">
              <label htmlFor="goal-avg" className="text-primary" style={{ fontSize: '0.85rem' }}>
                Target average (%)
              </label>
              <input
                id="goal-avg"
                type="number"
                min={0}
                max={100}
                step="0.1"
                className="input-grade"
                value={target}
                onChange={(e) => setTarget(e.target.value)}
              />
            </div>
            <hr className="panel-divider" />
            <div>
              <div className="text-muted" style={{ fontSize: '0.82rem' }}>
                To reach {targetNum !== null ? `${targetNum.toFixed(1)}%` : '—'} overall:
              </div>
              <div className="text-primary" style={{ fontSize: '0.95rem', marginTop: '0.2rem' }}>
                {neededNext === null
                  ? '—'
                  : neededNext > 100
                    ? `Over 100% needed (${neededNext.toFixed(2)}%)`
                    : neededNext <= 0
                      ? 'Goal already reached'
                      : `Need ${neededNext.toFixed(2)}% in 1 more course`}
              </div>
            </div>
          </div>
        </aside>
      </div>
    </>
  )
}
