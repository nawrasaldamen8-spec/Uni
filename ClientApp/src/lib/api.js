const API_BASE = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '')

async function extractError(response) {
  try {
    const data = await response.json()
    if (data?.detail) return data.detail
    if (data?.errors && typeof data.errors === 'object') {
      const firstKey = Object.keys(data.errors)[0]
      if (firstKey && data.errors[firstKey]?.length) return data.errors[firstKey][0]
    }
    if (data?.title) return data.title
  } catch {
    // Response had no JSON body.
  }
  return `Request failed (${response.status})`
}

export async function apiFetch(path, options = {}) {
  const { body, headers, ...rest } = options
  const response = await fetch(`${API_BASE}/api${path}`, {
    ...rest,
    credentials: 'include',
    headers: {
      ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}),
      ...headers,
    },
    ...(body !== undefined ? { body: JSON.stringify(body) } : {}),
  })

  if (!response.ok) {
    const message = await extractError(response)
    const err = new Error(message)
    err.status = response.status
    throw err
  }

  if (response.status === 204) return null
  const text = await response.text()
  return text ? JSON.parse(text) : null
}

export function buildQuery(params) {
  const search = new URLSearchParams()
  for (const [key, value] of Object.entries(params)) {
    if (value !== '' && value !== null && value !== undefined) {
      search.set(key, String(value))
    }
  }
  const qs = search.toString()
  return qs ? `?${qs}` : ''
}
