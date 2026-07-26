import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'
import {
  createProject,
  deleteProject,
  getProject,
  getProjectTasks,
  listProjects,
  updateProject,
  type ListProjectsParams,
} from '@/api/projects'
import { getErrorMessage } from '@/api/client'
import type { CreateProjectInput } from '@/lib/types'

export const projectKeys = {
  all: ['projects'] as const,
  list: (params: ListProjectsParams) => ['projects', 'list', params] as const,
  detail: (id: string) => ['projects', 'detail', id] as const,
  tasks: (id: string) => ['projects', id, 'tasks'] as const,
}

export function useProjects(params: ListProjectsParams = {}) {
  return useQuery({
    queryKey: projectKeys.list(params),
    queryFn: () => listProjects(params),
  })
}

export function useProject(id: string) {
  return useQuery({
    queryKey: projectKeys.detail(id),
    queryFn: () => getProject(id),
    enabled: Boolean(id),
  })
}

export function useProjectTasks(id: string) {
  return useQuery({
    queryKey: projectKeys.tasks(id),
    queryFn: () => getProjectTasks(id),
    enabled: Boolean(id),
  })
}

export function useCreateProject() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: CreateProjectInput) => createProject(input),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: projectKeys.all })
      toast.success('Project created')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not create project')),
  })
}

export function useUpdateProject() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, input }: { id: string; input: CreateProjectInput }) => updateProject(id, input),
    onSuccess: (project) => {
      qc.invalidateQueries({ queryKey: projectKeys.all })
      qc.invalidateQueries({ queryKey: projectKeys.detail(project.id) })
      toast.success('Project updated')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not update project')),
  })
}

export function useDeleteProject() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => deleteProject(id),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: projectKeys.all })
      toast.success('Project deleted')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not delete project')),
  })
}
