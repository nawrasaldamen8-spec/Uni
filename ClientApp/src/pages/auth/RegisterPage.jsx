import { useEffect, useId, useState } from 'react'
import { apiFetch } from '../../lib/api.js'
import { ROLE } from '../../lib/constants.js'
import './auth.css'

export function RegisterPage({ onGoLogin, onGoAbout }) {
  const nameId = useId()
  const deptId = useId()
  const pwdId = useId()
  const [departments, setDepartments] = useState([])
  const [name, setName] = useState('')
  const [role, setRole] = useState(ROLE.Student)
  const [departmentId, setDepartmentId] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [createdNumber, setCreatedNumber] = useState('')
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    let ignore = false
    apiFetch('/departments')
      .then((list) => {
        if (ignore) return
        setDepartments(list ?? [])
        if (list?.length) setDepartmentId(list[0].id)
      })
      .catch((err) => {
        if (!ignore) setError(err.message)
      })
    return () => {
      ignore = true
    }
  }, [])

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setSubmitting(true)
    try {
      const res = await apiFetch('/auth/register', {
        method: 'POST',
        body: { name: name.trim(), role, departmentId, password },
      })
      setCreatedNumber(res.userNumber)
    } catch (err) {
      setError(err.message)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-brand">
          <span className="badge badge-primary" style={{ alignSelf: 'flex-start' }}>NEW ACCOUNT</span>
          <h1>Join the Uni Portal</h1>
        </div>

        <div className="auth-form-pane">
          <h2>Create Account</h2>

          {error && <div className="alert alert-error" role="alert">{error}</div>}

          {createdNumber ? (
            <div className="auth-form">
              <div className="generated-box" role="status">
                <span>User Number</span>
                <strong>{createdNumber}</strong>
              </div>
              <button type="button" className="btn btn-primary btn-block" onClick={onGoLogin}>
                Sign In
              </button>
            </div>
          ) : (
            <form className="auth-form" onSubmit={handleSubmit}>
              <div className="field">
                <label htmlFor={nameId}>Full Name</label>
                <input
                  id={nameId}
                  name="name"
                  type="text"
                  autoComplete="name"
                  maxLength={100}
                  placeholder="Full name"
                  required
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                />
              </div>

              <div className="field">
                <label>Role</label>
                <div className="segmented" role="group" aria-label="Role">
                  <button
                    type="button"
                    className={`tab-btn ${role === ROLE.Student ? 'active' : ''}`}
                    aria-pressed={role === ROLE.Student}
                    onClick={() => setRole(ROLE.Student)}
                  >
                    Student
                  </button>
                  <button
                    type="button"
                    className={`tab-btn ${role === ROLE.Instructor ? 'active' : ''}`}
                    aria-pressed={role === ROLE.Instructor}
                    onClick={() => setRole(ROLE.Instructor)}
                  >
                    Instructor
                  </button>
                </div>
              </div>

              <div className="field">
                <label htmlFor={deptId}>Department</label>
                <select
                  id={deptId}
                  name="departmentId"
                  required
                  value={departmentId}
                  onChange={(e) => setDepartmentId(e.target.value)}
                >
                  {departments.map((d) => (
                    <option key={d.id} value={d.id}>{d.name}</option>
                  ))}
                </select>
              </div>

              <div className="field">
                <label htmlFor={pwdId}>Password</label>
                <input
                  id={pwdId}
                  name="password"
                  type="password"
                  autoComplete="new-password"
                  minLength={6}
                  maxLength={12}
                  placeholder="6–12 characters"
                  required
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
              </div>

              <button type="submit" className="btn btn-primary btn-block" disabled={submitting || !departmentId}>
                {submitting ? 'Creating...' : 'Create Account'}
              </button>
            </form>
          )}

          <div className="auth-footer">
            Already have an account?{' '}
            <button type="button" className="link-btn" onClick={onGoLogin}>
              Sign In
            </button>
            {' • '}
            <button type="button" className="link-btn" onClick={onGoAbout}>
              About
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
