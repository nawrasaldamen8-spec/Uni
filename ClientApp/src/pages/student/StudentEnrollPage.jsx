import { useCallback, useEffect, useState } from 'react'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch, buildQuery } from '../../lib/api.js'
import { daysLabel, formatTime } from '../../lib/constants.js'

export function StudentEnrollPage() {
  const [departments, setDepartments] = useState([])
  const [courses, setCourses] = useState([])
  const [enrolledSectionIds, setEnrolledSectionIds] = useState(() => new Set())
  const [search, setSearch] = useState('')
  const [departmentId, setDepartmentId] = useState('')
  const [expandedId, setExpandedId] = useState(null)
  const [enrollingId, setEnrollingId] = useState(null)
  const [feedback, setFeedback] = useState({ error: '', success: '' })

  const loadCourses = useCallback(async (q, dept) => {
    const query = buildQuery({ search: q.trim(), departmentId: dept })
    const list = await apiFetch(`/courses${query}`)
    const rows = list ?? []
    setCourses(rows)
    setExpandedId((prev) =>
      rows.some((c) => c.courseId === prev) ? prev : (rows[0]?.courseId ?? null)
    )
  }, [])

  useEffect(() => {
    let ignore = false
    Promise.all([
      apiFetch('/departments'),
      apiFetch('/courses'),
      apiFetch('/users/student/profile'),
    ])
      .then(([depts, list, profile]) => {
        if (ignore) return
        const rows = list ?? []
        setDepartments(depts ?? [])
        setCourses(rows)
        setExpandedId(rows[0]?.courseId ?? null)
        setEnrolledSectionIds(new Set((profile?.enrollments ?? []).map((e) => e.sectionId)))
      })
      .catch((err) => {
        if (!ignore) setFeedback({ error: err.message, success: '' })
      })
    return () => {
      ignore = true
    }
  }, [])

  async function handleFilter(e) {
    e.preventDefault()
    setFeedback({ error: '', success: '' })
    try {
      await loadCourses(search, departmentId)
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    }
  }

  async function handleEnroll(sectionId) {
    setFeedback({ error: '', success: '' })
    setEnrollingId(sectionId)
    try {
      await apiFetch('/enrollments', { method: 'POST', body: { sectionId } })
      setEnrolledSectionIds((prev) => new Set(prev).add(sectionId))
      setFeedback({ error: '', success: 'Enrolled successfully.' })
      await loadCourses(search, departmentId)
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    } finally {
      setEnrollingId(null)
    }
  }

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">Enroll in Courses</h1>
      </div>

      <search>
        <form className="filter-bar" onSubmit={handleFilter}>
          <input
            type="search"
            className="filter-grow"
            placeholder="Search..."
            aria-label="Search course"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <select
            className="filter-select"
            aria-label="Department"
            value={departmentId}
            onChange={(e) => setDepartmentId(e.target.value)}
          >
            <option value="">All Departments</option>
            {departments.map((d) => (
              <option key={d.id} value={d.id}>{d.name}</option>
            ))}
          </select>
          <button type="submit" className="btn btn-primary">Filter</button>
          <span className="text-muted" style={{ fontSize: '0.85rem' }}>
            {courses.length} {courses.length === 1 ? 'course' : 'courses'} found
          </span>
        </form>
      </search>

      {feedback.error && <div className="alert alert-error" role="alert">{feedback.error}</div>}
      {feedback.success && <div className="alert alert-success" role="status">{feedback.success}</div>}

      <section className="card card-flush" aria-label="Available courses">
        <div className="accordion-head">
          <div>CName</div>
          <div>Sections</div>
        </div>

        {courses.length === 0 ? (
          <div className="empty-state">No courses found.</div>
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
                            <th scope="col" className="text-center">SNumber</th>
                            <th scope="col" className="text-center">Capacity</th>
                            <th scope="col" className="text-center">Action</th>
                          </tr>
                        </thead>
                        <tbody>
                          {secCount === 0 ? (
                            <tr><td colSpan={5} className="empty-state">No sections available.</td></tr>
                          ) : (
                            course.sections.map((sec) => {
                              const isEnrolled = enrolledSectionIds.has(sec.sectionId)
                              const isFull = sec.enrolledCount >= sec.capacity
                              const isDisabled = isEnrolled || isFull || enrollingId === sec.sectionId
                              const label = isEnrolled ? 'Enrolled' : isFull ? 'Full' : enrollingId === sec.sectionId ? '...' : 'Enroll'
                              return (
                                <tr key={sec.sectionId}>
                                  <td>
                                    <span className="cell-time">
                                      <span>{formatTime(sec.startTime)} - {formatTime(sec.endTime)}</span>
                                      <StatusBadge value={daysLabel(sec.days)} />
                                    </span>
                                  </td>
                                  <td>{sec.instructorName}</td>
                                  <td className="text-center text-strong">{sec.sectionNum}</td>
                                  <td className={`text-center ${isFull ? 'text-danger' : 'text-success'}`}>
                                    {sec.enrolledCount} / {sec.capacity}
                                  </td>
                                  <td className="text-center">
                                    <button
                                      type="button"
                                      className={`btn btn-sm ${isEnrolled || isFull ? '' : 'btn-primary'}`}
                                      disabled={isDisabled}
                                      onClick={() => handleEnroll(sec.sectionId)}
                                    >
                                      {label}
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
                    {secCount} {secCount === 1 ? 'Section' : 'Sections'}
                  </span>
                </div>
              </div>
            )
          })
        )}
      </section>
    </>
  )
}
