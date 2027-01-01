import { useState } from 'react'
import { roleLabel } from '../lib/constants.js'
import { PasswordDialog } from './PasswordDialog.jsx'
import { StatusBadge, UserIcon } from './StatusBadge.jsx'

export function ProfileHeader({ profile, showPasswordButton = true }) {
  const [pwdOpen, setPwdOpen] = useState(false)
  if (!profile) return null
  const role = roleLabel(profile.role)

  return (
    <>
      <section className="card card-accent profile-header">
        <div className="profile-main">
          <div className="avatar avatar-lg">
            <UserIcon size={34} />
          </div>
          <div>
            <h1 className="profile-name">{profile.name}</h1>
            <div className="profile-badges">
              <StatusBadge value={role} />
              <span className="badge badge-tint">{profile.userNumber}</span>
              <span className="badge badge-soft">{profile.departmentName}</span>
            </div>
          </div>
        </div>
        {showPasswordButton && (
          <button type="button" className="btn btn-outline" onClick={() => setPwdOpen(true)}>
            Change Password
          </button>
        )}
      </section>
      {showPasswordButton && <PasswordDialog open={pwdOpen} onClose={() => setPwdOpen(false)} />}
    </>
  )
}
