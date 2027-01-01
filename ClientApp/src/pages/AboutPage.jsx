import { UserIcon } from '../components/StatusBadge.jsx'
import './about.css'

const TEAM = [
  { name: 'Nawras Asim Fawzi Mohammad', id: '232120' },
  { name: 'Issa Mohammad Issa Atiyeh', id: '230220' },
]

const TECHNOLOGIES = [
  '.NET 10',
  'ASP.NET Core Minimal APIs',
  'Clean Architecture',
  'DDD',
  'MediatR (CQRS)',
  'EF Core',
  'PostgreSQL',
  'Npgsql',
  'Cookie Authentication',
  'Swagger / OpenAPI',
  'HTML / CSS / JavaScript',
  'Docker',
  'Render',
]

export function AboutPage({ onBack }) {
  const content = (
    <div className="about-wrap">
      <div className="page-header">
        <h1 className="page-title">About</h1>
        {onBack && (
          <button type="button" className="btn btn-outline" onClick={onBack}>
            Back to Sign In
          </button>
        )}
      </div>

      <section className="card card-accent">
        <h2 className="section-title" style={{ marginBottom: '0.5rem' }}>Uni Portal</h2>
        <p>
          We built this university registration portal as a full-stack project covering
          student enrollment, weekly schedules, grade calculation, instructor grading,
          and admin management.
        </p>
      </section>

      <section className="team-grid" aria-label="Team members">
        {TEAM.map((member) => (
          <div key={member.id} className="card team-card">
            <div className="avatar">
              <UserIcon size={22} />
            </div>
            <div>
              <div className="team-name">{member.name}</div>
              <span className="badge badge-tint" style={{ marginTop: '0.35rem' }}>
                {member.id}
              </span>
            </div>
          </div>
        ))}
      </section>

      <section className="card">
        <h2 className="section-title">Technologies</h2>
        <div className="tech-list">
          {TECHNOLOGIES.map((tech) => (
            <span key={tech} className="badge badge-soft">{tech}</span>
          ))}
        </div>
      </section>
    </div>
  )

  if (!onBack) return content

  return (
    <main className="about-standalone">
      <div className="about-container">{content}</div>
    </main>
  )
}
