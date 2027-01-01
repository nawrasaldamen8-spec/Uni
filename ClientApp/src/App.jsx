import { useEffect, useState } from 'react'
import { Layout } from './components/Layout.jsx'
import { apiFetch } from './lib/api.js'
import { roleLabel } from './lib/constants.js'
import { AboutPage } from './pages/AboutPage.jsx'
import { AdminCoursesPage } from './pages/admin/AdminCoursesPage.jsx'
import { AdminProfilePage } from './pages/admin/AdminProfilePage.jsx'
import { AdminUsersPage } from './pages/admin/AdminUsersPage.jsx'
import { LoginPage } from './pages/auth/LoginPage.jsx'
import { RegisterPage } from './pages/auth/RegisterPage.jsx'
import { InstructorProfilePage } from './pages/instructor/InstructorProfilePage.jsx'
import { SectionStudentsPage } from './pages/instructor/SectionStudentsPage.jsx'
import { StudentCalcPage } from './pages/student/StudentCalcPage.jsx'
import { StudentEnrollPage } from './pages/student/StudentEnrollPage.jsx'
import { StudentProfilePage } from './pages/student/StudentProfilePage.jsx'
import { StudentSchedulePage } from './pages/student/StudentSchedulePage.jsx'

const NAV_BY_ROLE = {
  Student: [
    { key: 'profile', label: 'Profile' },
    { key: 'enroll', label: 'Enroll' },
    { key: 'calc', label: 'Calc' },
    { key: 'schedule', label: 'Schedule' },
  ],
  Instructor: [{ key: 'profile', label: 'Profile' }],
  Admin: [
    { key: 'profile', label: 'Profile' },
    { key: 'courses', label: 'Sections & Courses' },
    { key: 'users', label: 'Users' },
  ],
}

const ROUTE_MAP = {
  auth: { login: '/Login.aspx', register: '/Register.aspx', about: '/About.aspx' },
  Student: {
    profile: '/Student/Profile.aspx',
    enroll: '/Student/Enroll.aspx',
    calc: '/Student/Calc.aspx',
    schedule: '/Student/Schedule.aspx',
    about: '/About.aspx',
  },
  Instructor: {
    profile: '/Instructor/Profile.aspx',
    students: '/Instructor/Students.aspx',
    about: '/About.aspx',
  },
  Admin: {
    profile: '/Admin/Profile.aspx',
    courses: '/Admin/Courses.aspx',
    users: '/Admin/Users.aspx',
    about: '/About.aspx',
  },
}

function keyFromPath(map, pathname) {
  const lower = pathname.toLowerCase()
  return Object.entries(map).find(([, path]) => path.toLowerCase() === lower)?.[0] ?? null
}

function getInitialAuthView() {
  return keyFromPath(ROUTE_MAP.auth, window.location.pathname) ?? 'login'
}

export default function App() {
  const [user, setUser] = useState(null)
  const [checking, setChecking] = useState(true)
  const [authView, setAuthView] = useState(getInitialAuthView)
  const [activeKey, setActiveKey] = useState('profile')
  const [selectedSection, setSelectedSection] = useState(null)
  const [coursesTab, setCoursesTab] = useState('sections')

  useEffect(() => {
    let ignore = false
    apiFetch('/auth/me')
      .then((me) => {
        if (ignore) return
        setUser(me)
        const role = roleLabel(me.role)
        const matched = keyFromPath(ROUTE_MAP[role] ?? {}, window.location.pathname)
        if (matched && matched !== 'students') setActiveKey(matched)
      })
      .catch(() => {
        if (!ignore) setUser(null)
      })
      .finally(() => {
        if (!ignore) setChecking(false)
      })
    return () => {
      ignore = true
    }
  }, [])

  useEffect(() => {
    if (checking) return
    const targetPath = !user
      ? ROUTE_MAP.auth[authView]
      : (ROUTE_MAP[roleLabel(user.role)]?.[activeKey] ?? ROUTE_MAP[roleLabel(user.role)]?.profile)
    if (targetPath && window.location.pathname !== targetPath) {
      window.history.pushState(null, '', targetPath)
    }
  }, [checking, user, authView, activeKey])

  useEffect(() => {
    function handlePopState() {
      if (!user) {
        setAuthView(getInitialAuthView())
        return
      }
      const matched = keyFromPath(ROUTE_MAP[roleLabel(user.role)] ?? {}, window.location.pathname)
      if (!matched) return
      if (matched === 'students' && !selectedSection) {
        setActiveKey('profile')
        return
      }
      setActiveKey(matched)
    }
    window.addEventListener('popstate', handlePopState)
    return () => window.removeEventListener('popstate', handlePopState)
  }, [user, selectedSection])

  function handleLoggedIn(loggedInUser) {
    setUser(loggedInUser)
    setActiveKey('profile')
    setSelectedSection(null)
  }

  async function handleLogout() {
    try {
      await apiFetch('/auth/logout', { method: 'POST' })
    } catch {
      // Clear local session even if server cookie already expired.
    }
    setUser(null)
    setAuthView('login')
    setActiveKey('profile')
    setSelectedSection(null)
  }

  if (checking) return <div className="loading-screen">Loading...</div>

  if (!user) {
    if (authView === 'about') {
      return <AboutPage onBack={() => setAuthView('login')} />
    }
    return authView === 'register' ? (
      <RegisterPage onGoLogin={() => setAuthView('login')} onGoAbout={() => setAuthView('about')} />
    ) : (
      <LoginPage
        onLoggedIn={handleLoggedIn}
        onGoRegister={() => setAuthView('register')}
        onGoAbout={() => setAuthView('about')}
      />
    )
  }

  const role = roleLabel(user.role)
  const baseNav = NAV_BY_ROLE[role] ?? []
  const navItems =
    role === 'Instructor' && selectedSection
      ? [...baseNav, { key: 'students', label: 'Section Students' }]
      : baseNav

  function handleNavigate(key) {
    if (key === 'profile') setSelectedSection(null)
    if (key === 'courses') setCoursesTab('sections')
    setActiveKey(key)
  }

  function renderPage() {
    if (activeKey === 'about') return <AboutPage />
    if (role === 'Student') {
      if (activeKey === 'enroll') return <StudentEnrollPage />
      if (activeKey === 'calc') return <StudentCalcPage />
      if (activeKey === 'schedule') return <StudentSchedulePage />
      return <StudentProfilePage />
    }

    if (role === 'Instructor') {
      if (activeKey === 'students' && selectedSection) {
        return (
          <SectionStudentsPage
            section={selectedSection}
            onBack={() => {
              setSelectedSection(null)
              setActiveKey('profile')
            }}
          />
        )
      }
      return (
        <InstructorProfilePage
          onOpenSection={(sec) => {
            setSelectedSection(sec)
            setActiveKey('students')
          }}
        />
      )
    }

    if (role === 'Admin') {
      if (activeKey === 'courses') {
        return <AdminCoursesPage key={coursesTab} initialTab={coursesTab} />
      }
      if (activeKey === 'users') return <AdminUsersPage />
      return (
        <AdminProfilePage
          onGoCourses={() => {
            setCoursesTab('courses')
            setActiveKey('courses')
          }}
        />
      )
    }

    return null
  }

  return (
    <Layout
      user={user}
      navItems={navItems}
      activeKey={activeKey}
      onNavigate={handleNavigate}
      onLogout={handleLogout}
    >
      {renderPage()}
    </Layout>
  )
}
