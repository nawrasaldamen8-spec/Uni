import { roleLabel } from '../lib/constants.js'
import { UserIcon } from './StatusBadge.jsx'

export function Layout({ user, navItems, activeKey, onNavigate, onLogout, children }) {
  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand-label">UNI PORTAL</div>

        <div className="sidebar-user">
          <div className="avatar">
            <UserIcon size={22} />
          </div>
          <div className="sidebar-user-meta">
            <div className="sidebar-user-name">{user.name}</div>
            <div className="sidebar-user-role">{roleLabel(user.role)}</div>
          </div>
        </div>

        <nav className="sidebar-nav" aria-label="Main navigation">
          {navItems.map((item) => (
            <button
              key={item.key}
              type="button"
              className={`nav-btn ${activeKey === item.key ? 'active' : ''}`}
              aria-current={activeKey === item.key ? 'page' : undefined}
              onClick={() => onNavigate(item.key)}
            >
              {item.label}
            </button>
          ))}
        </nav>

        <div className="sidebar-footer">
          <button type="button" className="btn btn-outline btn-block" onClick={onLogout}>
            Logout
          </button>
          <button
            type="button"
            className={`nav-btn ${activeKey === 'about' ? 'active' : ''}`}
            aria-current={activeKey === 'about' ? 'page' : undefined}
            onClick={() => onNavigate('about')}
          >
            About
          </button>
        </div>
      </aside>

      <main className="main-content">{children}</main>
    </div>
  )
}
