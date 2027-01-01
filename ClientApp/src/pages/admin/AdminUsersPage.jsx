import { useEffect, useState } from 'react'
import { StatusBadge } from '../../components/StatusBadge.jsx'
import { apiFetch, buildQuery } from '../../lib/api.js'
import { ROLE, roleLabel } from '../../lib/constants.js'

export function AdminUsersPage() {
  const [departments, setDepartments] = useState([])
  const [users, setUsers] = useState([])
  const [departmentId, setDepartmentId] = useState('')
  const [role, setRole] = useState('')
  const [search, setSearch] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    let ignore = false
    Promise.all([apiFetch('/departments'), apiFetch('/users')])
      .then(([depts, list]) => {
        if (ignore) return
        setDepartments(depts ?? [])
        setUsers(list ?? [])
      })
      .catch((err) => {
        if (!ignore) setError(err.message)
      })
    return () => {
      ignore = true
    }
  }, [])

  async function handleFilter(e) {
    e.preventDefault()
    setError('')
    setLoading(true)
    try {
      const qs = buildQuery({ departmentId, role, search: search.trim() })
      const list = await apiFetch(`/users${qs}`)
      setUsers(list ?? [])
    } catch (err) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">Users Directory</h1>
      </div>

      <search>
        <form className="filter-card filter-bar" onSubmit={handleFilter}>
          <select
            className="filter-select"
            aria-label="Department"
            value={departmentId}
            onChange={(e) => setDepartmentId(e.target.value)}
          >
            <option value="">Department: All</option>
            {departments.map((d) => (
              <option key={d.id} value={d.id}>{d.name}</option>
            ))}
          </select>

          <select
            className="filter-select"
            aria-label="Role"
            value={role}
            onChange={(e) => setRole(e.target.value)}
          >
            <option value="">Role: All</option>
            <option value={ROLE.Admin}>Admin</option>
            <option value={ROLE.Instructor}>Instructor</option>
            <option value={ROLE.Student}>Student</option>
          </select>

          <input
            type="search"
            className="filter-grow"
            placeholder="Search..."
            aria-label="Search users"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />

          <button type="submit" className="btn btn-primary" disabled={loading}>
            {loading ? 'Loading...' : 'Apply Filter'}
          </button>
        </form>
      </search>

      {error && <div className="alert alert-error" role="alert">{error}</div>}

      <div className="table-wrap" tabIndex={0} role="region" aria-label="Users directory">
        <table>
          <thead>
            <tr>
              <th scope="col">User Number</th>
              <th scope="col">Name</th>
              <th scope="col">Role</th>
              <th scope="col">Department</th>
            </tr>
          </thead>
          <tbody>
            {users.length === 0 ? (
              <tr><td colSpan={4} className="empty-state">No users found.</td></tr>
            ) : (
              users.map((u) => (
                <tr key={u.id}>
                  <td className="text-primary">{u.userNumber}</td>
                  <td className="text-strong">{u.name}</td>
                  <td><StatusBadge value={roleLabel(u.role)} /></td>
                  <td className="text-muted">{u.departmentName}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </>
  )
}
