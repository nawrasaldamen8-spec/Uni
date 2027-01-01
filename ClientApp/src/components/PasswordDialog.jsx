import { useEffect, useId, useRef, useState } from 'react'
import { apiFetch } from '../lib/api.js'

export function PasswordDialog({ open, onClose }) {
  const dialogRef = useRef(null)
  const titleId = useId()
  const inputId = useId()
  const [newPassword, setNewPassword] = useState('')
  const [confirm, setConfirm] = useState('')
  const [status, setStatus] = useState({ error: '', success: '' })
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    const dialog = dialogRef.current
    if (!dialog) return
    if (open && !dialog.open) {
      setNewPassword('')
      setConfirm('')
      setStatus({ error: '', success: '' })
      dialog.showModal()
    } else if (!open && dialog.open) {
      dialog.close()
    }
  }, [open])

  async function handleSubmit(e) {
    e.preventDefault()
    if (newPassword !== confirm) {
      setStatus({ error: 'Passwords do not match.', success: '' })
      return
    }
    setSubmitting(true)
    setStatus({ error: '', success: '' })
    try {
      await apiFetch('/auth/password', { method: 'PUT', body: { newPassword } })
      setStatus({ error: '', success: 'Password updated.' })
      setNewPassword('')
      setConfirm('')
    } catch (err) {
      setStatus({ error: err.message, success: '' })
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby={titleId}
      onClose={onClose}
      closedby="any"
    >
      <form className="auth-form" onSubmit={handleSubmit}>
        <h1 id={titleId} style={{ fontSize: '1.25rem' }}>Change Password</h1>

        {status.error && <div className="alert alert-error" role="alert">{status.error}</div>}
        {status.success && <div className="alert alert-success" role="status">{status.success}</div>}

        <div className="field">
          <label htmlFor={inputId}>New Password</label>
          <input
            id={inputId}
            type="password"
            name="newPassword"
            autoComplete="new-password"
            minLength={6}
            maxLength={12}
            placeholder="6–12 characters"
            required
            autoFocus
            value={newPassword}
            onChange={(e) => setNewPassword(e.target.value)}
          />
        </div>

        <div className="field">
          <label htmlFor={`${inputId}-c`}>Confirm Password</label>
          <input
            id={`${inputId}-c`}
            type="password"
            name="confirmPassword"
            autoComplete="new-password"
            minLength={6}
            maxLength={12}
            placeholder="Re-enter password"
            required
            value={confirm}
            onChange={(e) => setConfirm(e.target.value)}
          />
        </div>

        <div className="dialog-actions">
          <button type="button" className="btn btn-soft" onClick={onClose}>Cancel</button>
          <button type="submit" className="btn btn-primary" disabled={submitting}>
            {submitting ? 'Saving...' : 'Save Password'}
          </button>
        </div>
      </form>
    </dialog>
  )
}
