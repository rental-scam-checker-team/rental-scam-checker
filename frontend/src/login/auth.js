const KEY = 'rscAdmin'

export function getAdmin() {
  try {
    const saved = sessionStorage.getItem(KEY)
    const admin = saved ? JSON.parse(saved) : null
    return admin?.token ? admin : null
  } catch {
    return null
  }
}

function forgetAdmin() {
  try {
    sessionStorage.removeItem(KEY)
  } catch {
    // nothing to remove
  }
}

export function authHeaders() {
  const admin = getAdmin()
  return admin ? { Authorization: `Bearer ${admin.token}` } : {}
}

// Use this instead of fetch for anything that changes data (POST, PUT, DELETE).
// It sends the login token, and if the API says the login is gone (401) it goes back to the login page.
export async function authFetch(url, options = {}) {
  const res = await fetch(url, {
    ...options,
    headers: { ...(options.headers ?? {}), ...authHeaders() },
  })

  if (res.status === 401) {
    forgetAdmin()
    window.location.assign('/login')
  }

  return res
}

export async function login(username, password) {
  let res
  try {
    res = await fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password }),
    })
  } catch {
    throw new Error('Could not reach the server. Is the API running?')
  }

  if (res.status === 401) throw new Error('Wrong username or password.')
  if (!res.ok) throw new Error(`Login failed (${res.status})`)

  const admin = await res.json()
  try {
    sessionStorage.setItem(KEY, JSON.stringify(admin))
  } catch {
    // storage blocked: the admin stays signed in only until the page reloads
  }
  return admin
}

export function logout() {
  const headers = authHeaders()
  forgetAdmin()
  fetch('/api/auth/logout', { method: 'POST', headers }).catch(() => {
    // the API may be stopped: the token runs out by itself
  })
}
