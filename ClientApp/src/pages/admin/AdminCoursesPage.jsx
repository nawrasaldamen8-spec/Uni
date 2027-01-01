import { useCallback, useEffect, useId, useState } from 'react'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch } from '../../lib/api.js'
import { DAYS, daysLabel, formatTime, toApiTime } from '../../lib/constants.js'
import './admin.css'

export function AdminCoursesPage({ initialTab = 'sections' }) {
  const courseSelId = useId()
  const instSelId = useId()
  const fromId = useId()
  const toId = useId()
  const courseNameId = useId()
  const deptSelId = useId()
  const deptNameId = useId()

  const [tab, setTab] = useState(initialTab)
  const [courses, setCourses] = useState([])
  const [departments, setDepartments] = useState([])
  const [instructors, setInstructors] = useState([])
  const [expandedId, setExpandedId] = useState(null)
  const [feedback, setFeedback] = useState({ error: '', success: '' })

  const [secForm, setSecForm] = useState({
    courseId: '',
    instructorId: '',
    startTime: '09:00',
    endTime: '10:30',
    days: DAYS.SunMon,
  })
  const [courseName, setCourseName] = useState('')
  const [courseDeptId, setCourseDeptId] = useState('')
  const [deptName, setDeptName] = useState('')
  const [busy, setBusy] = useState(false)

  const refreshData = useCallback(async () => {
    const [courseList, deptList, instList] = await Promise.all([
      apiFetch('/courses'),
      apiFetch('/departments'),
      apiFetch('/users/instructors'),
    ])
    setCourses(courseList ?? [])
    setDepartments(deptList ?? [])
    setInstructors(instList ?? [])
    setExpandedId((prev) => prev ?? courseList?.[0]?.courseId ?? null)
    setSecForm((prev) => ({
      ...prev,
      courseId: prev.courseId || courseList?.[0]?.courseId || '',
      instructorId: prev.instructorId || instList?.[0]?.id || '',
    }))
    setCourseDeptId((prev) => prev || deptList?.[0]?.id || '')
  }, [])

  useEffect(() => {
    let ignore = false
    Promise.all([apiFetch('/courses'), apiFetch('/departments'), apiFetch('/users/instructors')])
      .then(([courseList, deptList, instList]) => {
        if (ignore) return
        setCourses(courseList ?? [])
        setDepartments(deptList ?? [])
        setInstructors(instList ?? [])
        setExpandedId(courseList?.[0]?.courseId ?? null)
        setSecForm((prev) => ({
          ...prev,
          courseId: courseList?.[0]?.courseId ?? '',
          instructorId: instList?.[0]?.id ?? '',
        }))
        setCourseDeptId(deptList?.[0]?.id ?? '')
      })
      .catch((err) => {
        if (!ignore) setFeedback({ error: err.message, success: '' })
      })
    return () => {
      ignore = true
    }
  }, [])

  async function runAction(action, successMsg) {
    setBusy(true)
    setFeedback({ error: '', success: '' })
    try {
      await action()
      await refreshData()
      setFeedback({ error: '', success: successMsg })
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    } finally {
      setBusy(false)
    }
  }

  function handleCreateSection(e) {
    e.preventDefault()
    runAction(
      () =>
        apiFetch('/sections', {
          method: 'POST',
          body: {
            startTime: toApiTime(secForm.startTime),
            endTime: toApiTime(secForm.endTime),
            days: Number(secForm.days),
            courseId: secForm.courseId,
            instructorId: secForm.instructorId,
          },
        }),
      'Section created.'
    )
  }

  function handleDeleteSection(sectionId) {
    runAction(() => apiFetch(`/sections/${sectionId}`, { method: 'DELETE' }), 'Section deleted.')
  }

  function handleCreateCourse(e) {
    e.preventDefault()
    runAction(async () => {
      await apiFetch('/courses', {
        method: 'POST',
        body: { name: courseName.trim(), departmentId: courseDeptId },
      })
      setCourseName('')
    }, 'Course created.')
  }

  function handleCreateDepartment(e) {
    e.preventDefault()
    runAction(async () => {
      await apiFetch('/departments', {
        method: 'POST',
        body: { name: deptName.trim() },
      })
      setDeptName('')
    }, 'Department added.')
  }

  return (
    <div className="admin-courses-grid">
      <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem', minWidth: 0 }}>
        <div className="page-header">
          <h1 className="page-title">Sections &amp; Courses</h1>
          <button
            type="button"
            className="btn btn-primary"
            onClick={() => setTab((prev) => (prev === 'sections' ? 'courses' : 'sections'))}
          >
            Create +
          </button>
        </div>

        {feedback.error && <div className="alert alert-error" role="alert">{feedback.error}</div>}
        {feedback.success && <div className="alert alert-success" role="status">{feedback.success}</div>}

        <section className="card card-flush" aria-label="Courses and sections">
          <div className="accordion-head">
            <div>CName</div>
            <div>Sections</div>
          </div>

          {courses.length === 0 ? (
            <div className="empty-state">No courses yet.</div>
          ) : (
            courses.map((course, idx) => {
              const isOpen = expandedId === course.courseId
              const secCount = course.sections?.length ?? 0
              return (
                <div key={course.courseId} className="accordion-row">
                  <div className="accordion-main">
                    <button
                      type="button"
                      className="course-toggle"
                      aria-expanded={isOpen}
                      onClick={() => setExpandedId(isOpen ? null : course.courseId)}
                    >
                      <span className="course-toggle-left">
                        <span>{idx + 1}. {course.courseName}</span>
                        <span className="badge badge-soft">{course.departmentName}</span>
                      </span>
                      <span aria-hidden="true">{isOpen ? '▾' : '▸'}</span>
                    </button>

                    {isOpen && (
                      <div className="table-wrap nested-sections" tabIndex={0} role="region" aria-label={`${course.courseName} sections`}>
                        <table>
                          <thead>
                            <tr>
                              <th scope="col">CTime</th>
                              <th scope="col">IName</th>
                              <th scope="col" className="text-center">S#</th>
                              <th scope="col" className="text-center">Cap</th>
                              <th scope="col" className="text-center" aria-label="Delete" />
                            </tr>
                          </thead>
                          <tbody>
                            {secCount === 0 ? (
                              <tr><td colSpan={5} className="empty-state">No sections.</td></tr>
                            ) : (
                              course.sections.map((sec) => {
                                const canDelete = sec.enrolledCount === 0
                                return (
                                  <tr key={sec.sectionId}>
                                    <td>
                                      <span className="cell-time">
                                        <span>{formatTime(sec.startTime)}–{formatTime(sec.endTime)}</span>
                                        <StatusBadge value={daysLabel(sec.days)} />
                                      </span>
                                    </td>
                                    <td className="text-muted">{sec.instructorName}</td>
                                    <td className="text-center text-strong">{sec.sectionNum}</td>
                                    <td className={`text-center ${canDelete ? 'text-success' : 'text-strong'}`}>
                                      {sec.enrolledCount}/{sec.capacity}
                                    </td>
                                    <td className="text-center">
                                      <button
                                        type="button"
                                        className="btn btn-danger btn-sm"
                                        disabled={!canDelete || busy}
                                        onClick={() => handleDeleteSection(sec.sectionId)}
                                      >
                                        Del
                                      </button>
                                    </td>
                                  </tr>
                                )
                              })
                            )}
                          </tbody>
                        </table>
                      </div>
                    )}
                  </div>
                  <div className="accordion-side">
                    <span className={`badge ${isOpen ? 'badge-tint' : 'badge-soft'}`}>
                      {secCount} Sec
                    </span>
                  </div>
                </div>
              )
            })
          )}
        </section>
      </div>

      <aside className="card card-accent create-panel" aria-label="Create panel">
        <div className="segmented" role="tablist" aria-label="Create mode">
          <button
            type="button"
            role="tab"
            aria-selected={tab === 'sections'}
            className={`tab-btn ${tab === 'sections' ? 'active' : ''}`}
            onClick={() => setTab('sections')}
          >
            Sections
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={tab === 'courses'}
            className={`tab-btn ${tab === 'courses' ? 'active' : ''}`}
            onClick={() => setTab('courses')}
          >
            Courses
          </button>
        </div>

        {tab === 'sections' ? (
          <form className="auth-form" onSubmit={handleCreateSection}>
            <h2 className="section-title">New Section</h2>

            <div className="field">
              <label htmlFor={courseSelId}>Course</label>
              <select
                id={courseSelId}
                required
                value={secForm.courseId}
                onChange={(e) => setSecForm((p) => ({ ...p, courseId: e.target.value }))}
              >
                {courses.map((c) => (
                  <option key={c.courseId} value={c.courseId}>{c.courseName}</option>
                ))}
              </select>
            </div>

            <div className="field">
              <label htmlFor={instSelId}>Instructor</label>
              <select
                id={instSelId}
                required
                value={secForm.instructorId}
                onChange={(e) => setSecForm((p) => ({ ...p, instructorId: e.target.value }))}
              >
                {instructors.map((i) => (
                  <option key={i.id} value={i.id}>{i.name}</option>
                ))}
              </select>
            </div>

            <div className="time-pair">
              <div className="field">
                <label htmlFor={fromId}>From</label>
                <input
                  id={fromId}
                  type="time"
                  required
                  value={secForm.startTime}
                  onChange={(e) => setSecForm((p) => ({ ...p, startTime: e.target.value }))}
                />
              </div>
              <span className="time-sep" aria-hidden="true">–</span>
              <div className="field">
                <label htmlFor={toId}>To</label>
                <input
                  id={toId}
                  type="time"
                  required
                  value={secForm.endTime}
                  onChange={(e) => setSecForm((p) => ({ ...p, endTime: e.target.value }))}
                />
              </div>
            </div>

            <div className="field">
              <label>Days</label>
              <div className="segmented" role="group" aria-label="Days">
                <button
                  type="button"
                  className={`tab-btn ${secForm.days === DAYS.SunMon ? 'active' : ''}`}
                  aria-pressed={secForm.days === DAYS.SunMon}
                  onClick={() => setSecForm((p) => ({ ...p, days: DAYS.SunMon }))}
                >
                  SunMon
                </button>
                <button
                  type="button"
                  className={`tab-btn ${secForm.days === DAYS.TueWed ? 'active' : ''}`}
                  aria-pressed={secForm.days === DAYS.TueWed}
                  onClick={() => setSecForm((p) => ({ ...p, days: DAYS.TueWed }))}
                >
                  TueWed
                </button>
              </div>
            </div>

            <button
              type="submit"
              className="btn btn-primary btn-block"
              disabled={busy || !secForm.courseId || !secForm.instructorId}
            >
              Create Section
            </button>
          </form>
        ) : (
          <div className="auth-form">
            <form className="auth-form" onSubmit={handleCreateCourse}>
              <h2 className="section-title">New Course</h2>

              <div className="field">
                <label htmlFor={courseNameId}>Course Name</label>
                <input
                  id={courseNameId}
                  type="text"
                  maxLength={150}
                  placeholder="Course name"
                  required
                  value={courseName}
                  onChange={(e) => setCourseName(e.target.value)}
                />
              </div>

              <div className="field">
                <label htmlFor={deptSelId}>Department</label>
                <select
                  id={deptSelId}
                  required
                  value={courseDeptId}
                  onChange={(e) => setCourseDeptId(e.target.value)}
                >
                  {departments.map((d) => (
                    <option key={d.id} value={d.id}>{d.name}</option>
                  ))}
                </select>
              </div>

              <button
                type="submit"
                className="btn btn-primary btn-block"
                disabled={busy || !courseDeptId}
              >
                Create Course
              </button>
            </form>

            <hr className="panel-divider" />

            <form className="auth-form" onSubmit={handleCreateDepartment}>
              <h2 className="section-title">New Department</h2>

              <div className="field">
                <label htmlFor={deptNameId}>Department Name</label>
                <input
                  id={deptNameId}
                  type="text"
                  maxLength={100}
                  placeholder="Department name"
                  required
                  value={deptName}
                  onChange={(e) => setDeptName(e.target.value)}
                />
              </div>

              <button type="submit" className="btn btn-outline btn-block" disabled={busy}>
                Add Department
              </button>
            </form>
          </div>
        )}
      </aside>
    </div>
  )
}
