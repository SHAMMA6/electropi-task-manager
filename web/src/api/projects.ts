import { api } from './client'
import type { CreateProjectInput, PagedResult, Project, Task } from '@/lib/types'

export interface ListProjectsParams {
  search?: string
  page?: number
  pageSize?: number
  sort?: string
}

export async function listProjects(params: ListProjectsParams = {}): Promise<PagedResult<Project>> {
  const { data } = await api.get<PagedResult<Project>>('/projects', { params })
  return data
}

export async function getProject(id: string): Promise<Project> {
  const { data } = await api.get<Project>(`/projects/${id}`)
  return data
}

export async function getProjectTasks(id: string): Promise<Task[]> {
  const { data } = await api.get<Task[]>(`/projects/${id}/tasks`)
  return data
}

export async function createProject(input: CreateProjectInput): Promise<Project> {
  const { data } = await api.post<Project>('/projects', input)
  return data
}

export async function updateProject(id: string, input: CreateProjectInput): Promise<Project> {
  const { data } = await api.put<Project>(`/projects/${id}`, input)
  return data
}

export async function deleteProject(id: string): Promise<void> {
  await api.delete(`/projects/${id}`)
}
