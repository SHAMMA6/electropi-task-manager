import { useMutation, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'
import { changeTaskStatus, createTask, deleteTask, updateTask } from '@/api/tasks'
import { getErrorMessage } from '@/api/client'
import { projectKeys } from './useProjects'
import type { CreateTaskInput, Task, TaskStatus, UpdateTaskInput } from '@/lib/types'

/** Invalidate everything a task change can affect: the project's task list, its detail (task
 *  count), and the projects list (grid counts). */
function invalidateForProject(qc: ReturnType<typeof useQueryClient>, projectId: string) {
  qc.invalidateQueries({ queryKey: projectKeys.tasks(projectId) })
  qc.invalidateQueries({ queryKey: projectKeys.detail(projectId) })
  qc.invalidateQueries({ queryKey: ['projects', 'list'] })
}

export function useCreateTask() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: CreateTaskInput) => createTask(input),
    onSuccess: (task) => {
      invalidateForProject(qc, task.projectId)
      toast.success('Task created')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not create task')),
  })
}

export function useUpdateTask() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, input }: { id: string; input: UpdateTaskInput }) => updateTask(id, input),
    onSuccess: (task) => {
      invalidateForProject(qc, task.projectId)
      toast.success('Task updated')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not update task')),
  })
}

export function useDeleteTask() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id }: { id: string; projectId: string }) => deleteTask(id),
    onSuccess: (_data, { projectId }) => {
      invalidateForProject(qc, projectId)
      toast.success('Task deleted')
    },
    onError: (e) => toast.error(getErrorMessage(e, 'Could not delete task')),
  })
}

interface ChangeStatusVars {
  id: string
  status: TaskStatus
  projectId: string
}

/**
 * Optimistic status change — the heart of the Kanban drag. The card moves instantly by patching
 * the cached task list; if the request fails we roll back to the snapshot and toast the error.
 */
export function useChangeTaskStatus() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, status }: ChangeStatusVars) => changeTaskStatus(id, status),
    onMutate: async ({ id, status, projectId }) => {
      await qc.cancelQueries({ queryKey: projectKeys.tasks(projectId) })
      const previous = qc.getQueryData<Task[]>(projectKeys.tasks(projectId))
      qc.setQueryData<Task[]>(projectKeys.tasks(projectId), (old) =>
        old?.map((t) => (t.id === id ? { ...t, status } : t)),
      )
      return { previous, projectId }
    },
    onError: (e, _vars, context) => {
      if (context?.previous) {
        qc.setQueryData(projectKeys.tasks(context.projectId), context.previous)
      }
      toast.error(getErrorMessage(e, 'Could not move task'))
    },
    onSettled: (_data, _e, { projectId }) => {
      invalidateForProject(qc, projectId)
    },
  })
}
