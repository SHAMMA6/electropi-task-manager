// Mirrors the backend DTOs. Status is a string union (not a TS enum) to satisfy the
// project's `erasableSyntaxOnly` compiler setting and to match the API, which serialises
// the status enum as its name ("ToDo" / "InProgress" / "Done").

export const TASK_STATUSES = ['ToDo', 'InProgress', 'Done'] as const
export type TaskStatus = (typeof TASK_STATUSES)[number]

export const STATUS_LABELS: Record<TaskStatus, string> = {
  ToDo: 'To Do',
  InProgress: 'In Progress',
  Done: 'Done',
}

export interface Project {
  id: string
  name: string
  description: string | null
  createdAt: string
  taskCount: number
}

export interface Task {
  id: string
  title: string
  description: string | null
  status: TaskStatus
  dueDate: string | null
  projectId: string
  createdAt: string
  updatedAt: string | null
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface CreateProjectInput {
  name: string
  description?: string | null
}

export interface CreateTaskInput {
  title: string
  description?: string | null
  status: TaskStatus
  dueDate?: string | null
  projectId: string
}

export interface UpdateTaskInput {
  title: string
  description?: string | null
  status: TaskStatus
  dueDate?: string | null
}
