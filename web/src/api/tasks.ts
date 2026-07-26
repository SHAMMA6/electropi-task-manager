import { api } from './client'
import type { CreateTaskInput, PagedResult, Task, TaskStatus, UpdateTaskInput } from '@/lib/types'

export interface ListTasksParams {
  status?: TaskStatus
  projectId?: string
  page?: number
  pageSize?: number
  sort?: string
}

export async function listTasks(params: ListTasksParams = {}): Promise<PagedResult<Task>> {
  const { data } = await api.get<PagedResult<Task>>('/tasks', { params })
  return data
}

export async function createTask(input: CreateTaskInput): Promise<Task> {
  const { data } = await api.post<Task>('/tasks', input)
  return data
}

export async function updateTask(id: string, input: UpdateTaskInput): Promise<Task> {
  const { data } = await api.put<Task>(`/tasks/${id}`, input)
  return data
}

export async function changeTaskStatus(id: string, status: TaskStatus): Promise<Task> {
  const { data } = await api.patch<Task>(`/tasks/${id}/status`, { status })
  return data
}

export async function deleteTask(id: string): Promise<void> {
  await api.delete(`/tasks/${id}`)
}
