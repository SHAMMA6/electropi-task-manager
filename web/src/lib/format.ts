import { format, isPast, isToday } from 'date-fns'

/** "Jul 26, 2026" — safe for null/invalid input. */
export function formatDate(value: string | null | undefined): string {
  if (!value) return ''
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '' : format(date, 'MMM d, yyyy')
}

/** A task is overdue if it has a due date in the past and isn't finished. */
export function isOverdue(dueDate: string | null, done: boolean): boolean {
  if (!dueDate || done) return false
  const date = new Date(dueDate)
  if (Number.isNaN(date.getTime())) return false
  return isPast(date) && !isToday(date)
}

/** Convert an ISO datetime to the yyyy-MM-dd value an <input type="date"> expects. */
export function toDateInputValue(value: string | null | undefined): string {
  if (!value) return ''
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '' : format(date, 'yyyy-MM-dd')
}
