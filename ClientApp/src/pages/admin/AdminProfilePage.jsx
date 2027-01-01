import { useEffect, useId, useState } from 'react'
import { ProfileHeader } from '../../components/ProfileHeader.jsx'
import { apiFetch } from '../../lib/api.js'
import './admin.css'

export function AdminProfilePage({ onGoCourses }) {
  const newPwdId = useId()
  const confirmId = useId()
  const [profile, setProfile] = useState(null)
  const [departments, setDepartments] = useState([])
  const [stats, setStats] = useState({ users: 0, courses: 0, sections: 0 })
  const [newPassword, setNewPassword] = useState('')
  const [confirm, setConfirm] = useState('')
  const [feedback, setFeedback] = useState({ error: '', success: '' })
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    let ignore = false
    Promise.all([
      apiFetch('/users/admin/profile'),
      apiFetch('/departments'),
      apiFetch('/users'),
      apiFetch('/courses'),
    ])
      .then(([prof, depts, users, courses]) => {
        if (ignore) return
        setProfile(prof)
        setDepartments(depts ?? [])
        const courseList = courses ?? []
        const sectionCount = courseList.reduce((sum, c) => sum + (c.sections?.length ?? 0), 0)
        setStats({
          users: (users ?? []).length,
          courses: courseList.length,
          sections: sectionCount,
        })
      })
      .catch((err) => {
        if (!ignore) setFeedback({ error: err.message, success: '' })
      })
    return () => {
      ignore = true
    }
  }, [])

  async function handlePasswordUpdate(e) {
    e.preventDefault()
    if (newPassword !== confirm) {
      setFeedback({ error: 'Passwords do not match.', success: '' })
      return
    }
    setSubmitting(true)
    setFeedback({ error: '', success: '' })
    try {
      await apiFetch('/auth/password', { method: 'PUT', body: { newPassword } })
      setFeedback({ error: '', success: 'Password updated.' })
      setNewPassword('')
      setConfirm('')
    } catch (err) {
      setFeedback({ error: err.message, success: '' })
    } finally {
      setSubmitting(false)
    }
  }

  if (!profile && !feedback.error) return <div className="text-muted">Loading...</div>

  return (
    <>
      <ProfileHeader profile={profile} showPasswordButton={false} />

      <h2 className="section-title">System Overview</h2>
      <section className="kpi-grid" aria-label="System metrics">
        <div className="kpi-card">
          <div className="stat-label">Total Users</div>
          <div className="kpi-num">{stats.users}</div>
        </div>
        <div className="kpi-card">
          <div className="stat-label">Courses</div>
          <div className="kpi-num">{stats.courses}</div>
        </div>
        <div className="kpi-card">
          <div className="stat-label">Active Sections</div>
          <div className="kpi-num">{stats.sections}</div>
        </div>
        <div className="kpi-card">
          <div className="stat-label">Departments</div>
          <div className="kpi-num">{departments.length}</div>
        </div>
      </section>

      <div className="admin-profile-grid">
        <section className="card">
          <div className="page-header" style={{ marginBottom: '1rem' }}>
            <h2 className="section-title">Departments</h2>
            <button type="button" className="btn btn-soft btn-sm" onClick={onGoCourses}>
              + Add Department
            </button>
          </div>
          <div className="dept-list">
            {departments.length === 0 ? (
              <div className="empty-state">No departments.</div>
            ) : (
              departments.map((d) => (
                <div key={d.id} className="dept-row">
                  <span>{d.name}</span>
                </div>
              ))
            )}
          </div>
        </section>

        <section className="card">
          <h2 className="section-title" style={{ marginBottom: '1rem' }}>Quick Account Actions</h2>

          {feedback.error && <div className="alert alert-error" role="alert" style={{ marginBottom: '0.75rem' }}>{feedback.error}</div>}
          {feedback.success && <div className="alert alert-success" role="status" style={{ marginBottom: '0.75rem' }}>{feedback.success}</div>}

          <form className="auth-form" onSubmit={handlePasswordUpdate}>
            <div className="field">
              <label htmlFor={newPwdId}>New Password</label>
              <input
                id={newPwdId}
                type="password"
                autoComplete="new-password"
                minLength={6}
                maxLength={12}
                placeholder="6–12 characters"
                required
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
              />
            </div>

            <div className="field">
              <label htmlFor={confirmId}>Confirm Password</label>
              <input
                id={confirmId}
                type="password"
                autoComplete="new-password"
                minLength={6}
                maxLength={12}
                placeholder="Re-enter password"
                required
                value={confirm}
                onChange={(e) => setConfirm(e.target.value)}
              />
            </div>

            <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
              {submitting ? 'Updating...' : 'Update Password'}
            </button>
          </form>
        </section>
      </div>
    </>
  )
}
