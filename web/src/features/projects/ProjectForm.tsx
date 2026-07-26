import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Textarea } from '@/components/ui/textarea'
import { Label } from '@/components/ui/label'
import { projectSchema, type ProjectFormValues } from '@/lib/validation'
import { useCreateProject, useUpdateProject } from '@/hooks/useProjects'
import type { Project } from '@/lib/types'

interface ProjectFormProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  project?: Project
}

export function ProjectForm({ open, onOpenChange, project }: ProjectFormProps) {
  const isEdit = Boolean(project)
  const createMutation = useCreateProject()
  const updateMutation = useUpdateProject()
  const saving = createMutation.isPending || updateMutation.isPending

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<ProjectFormValues>({
    resolver: zodResolver(projectSchema),
    defaultValues: { name: '', description: '' },
  })

  // Re-seed the form whenever the dialog opens (for a new project or a specific one to edit).
  useEffect(() => {
    if (open) {
      reset({ name: project?.name ?? '', description: project?.description ?? '' })
    }
  }, [open, project, reset])

  const onSubmit = handleSubmit((values) => {
    const input = { name: values.name, description: values.description || null }
    const mutation = isEdit
      ? updateMutation.mutateAsync({ id: project!.id, input })
      : createMutation.mutateAsync(input)
    mutation.then(() => onOpenChange(false)).catch(() => undefined)
  })

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{isEdit ? 'Edit project' : 'New project'}</DialogTitle>
          <DialogDescription>
            {isEdit ? 'Update the project details.' : 'Create a project to group your tasks.'}
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={onSubmit} className="grid gap-4">
          <div className="grid gap-1.5">
            <Label htmlFor="name">Name</Label>
            <Input id="name" placeholder="Website Redesign" {...register('name')} />
            {errors.name && <p className="text-xs text-destructive">{errors.name.message}</p>}
          </div>

          <div className="grid gap-1.5">
            <Label htmlFor="description">Description</Label>
            <Textarea id="description" placeholder="Optional details…" {...register('description')} />
            {errors.description && (
              <p className="text-xs text-destructive">{errors.description.message}</p>
            )}
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)} disabled={saving}>
              Cancel
            </Button>
            <Button type="submit" disabled={saving}>
              {saving ? 'Saving…' : isEdit ? 'Save changes' : 'Create project'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
