import { useId, useState } from 'react'
import { apiFetch } from '../../lib/api.js'
import './auth.css'

export function LoginPage({ onLoggedIn, onGoRegister, onGoAbout }) {
  const userNumId = useId()
  const pwdId = useId()
  const [userNumber, setUserNumber] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setSubmitting(true)
    try {
      const user = await apiFetch('/auth/login', {
        method: 'POST',
        body: { userNumber: userNumber.trim(), password },
      })
      onLoggedIn(user)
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
          <span className="badge badge-primary" style={{ alignSelf: 'flex-start' }}>UNI PORTAL</span>
          <h1>University Course &amp; Registration Portal</h1>
        </div>

        <div className="auth-form-pane">
          <h2>Welcome Back</h2>

          {error && <div className="alert alert-error" role="alert">{error}</div>}

          <form className="auth-form" onSubmit={handleSubmit}>
            <div className="field">
              <label htmlFor={userNumId}>User Number</label>
              <input
                id={userNumId}
                name="userNumber"
                type="text"
                autoComplete="username"
                autoCorrect="off"
                autoCapitalize="none"
                spellCheck="false"
                placeholder="STU2600147"
                required
                value={userNumber}
                onChange={(e) => setUserNumber(e.target.value)}
              />
            </div>

            <div className="field">
              <label htmlFor={pwdId}>Password</label>
              <input
                id={pwdId}
                name="password"
                type="password"
                autoComplete="current-password"
                minLength={6}
                maxLength={12}
                placeholder="6–12 characters"
                required
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
            </div>

            <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
              {submitting ? 'Signing in...' : 'Sign In'}
            </button>
          </form>

          <div className="auth-footer">
            Don&apos;t have an account?{' '}
            <button type="button" className="link-btn" onClick={onGoRegister}>
              Register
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
