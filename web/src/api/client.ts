import axios from 'axios'

/**
 * Single axios instance. baseURL is the relative "/api" so the exact same build works in dev
 * (Vite proxies to the backend) and in production (nginx proxies /api to the API container).
 */
export const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
})

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

/** Turn an axios/ProblemDetails error into a human-readable message for toasts. */
export function getErrorMessage(error: unknown, fallback = 'Something went wrong'): string {
  if (axios.isAxiosError(error)) {
    const problem = error.response?.data as ProblemDetails | undefined
    if (problem?.errors) {
      const first = Object.values(problem.errors).flat()[0]
      if (first) return first
    }
    return problem?.detail || problem?.title || error.message || fallback
  }
  return fallback
}
