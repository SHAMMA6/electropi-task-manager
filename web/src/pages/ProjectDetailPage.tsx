import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ArrowLeft, Pencil, Plus, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { ProjectForm } from '@/features/projects/ProjectForm'
import { TaskForm } from '@/features/tasks/TaskForm'
import { KanbanBoard } from '@/features/tasks/KanbanBoard'
import { useProject, useProjectTasks, useDeleteProject } from '@/hooks/useProjects'
import { formatDate } from '@/lib/format'

export function ProjectDetailPage() {
  const { id = '' } = useParams()
  const navigate = useNavigate()
  const [editing, setEditing] = useState(false)
  const [confirming, setConfirming] = useState(false)
  const [addingTask, setAddingTask] = useState(false)

  const projectQuery = useProject(id)
  const tasksQuery = useProjectTasks(id)
  const deleteMutation = useDeleteProject()

  const project = projectQuery.data

  if (projectQuery.isError) {
    return (
      <div className="mx-auto max-w-6xl px-4 py-8">
        <BackLink />
        <Card className="p-8 text-center text-sm text-destructive">Project not found.</Card>
      </div>
    )
  }

  return (
    <div className="mx-auto max-w-6xl px-4 py-8 sm:px-6">
      <BackLink />

      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div className="min-w-0">
          {projectQuery.isLoading ? (
            <div className="space-y-2">
              <Skeleton className="h-8 w-64" />
              <Skeleton className="h-4 w-80" />
            </div>
          ) : (
            <>
              <h1 className="truncate text-2xl font-bold tracking-tight">{project?.name}</h1>
              {project?.description && (
                <p className="mt-1 max-w-2xl text-sm text-muted-foreground">{project.description}</p>
              )}
              <p className="mt-1 text-xs text-muted-foreground">
                Created {formatDate(project?.createdAt)} · {project?.taskCount ?? 0} tasks
              </p>
            </>
          )}
        </div>

        <div className="flex shrink-0 items-center gap-2">
          <Button variant="outline" size="icon" aria-label="Edit project" onClick={() => setEditing(true)}>
            <Pencil className="size-4" />
          </Button>
          <Button
            variant="outline"
            size="icon"
            aria-label="Delete project"
            onClick={() => setConfirming(true)}
          >
            <Trash2 className="size-4 text-destructive" />
          </Button>
          <Button onClick={() => setAddingTask(true)}>
            <Plus className="size-4" /> Add Task
          </Button>
        </div>
      </div>

      {tasksQuery.isLoading ? (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {Array.from({ length: 3 }).map((_, i) => (
            <Skeleton key={i} className="h-96 w-full rounded-xl" />
          ))}
        </div>
      ) : (
        <KanbanBoard tasks={tasksQuery.data ?? []} projectId={id} />
      )}

      {project && <ProjectForm open={editing} onOpenChange={setEditing} project={project} />}
      <TaskForm open={addingTask} onOpenChange={setAddingTask} projectId={id} />
      <ConfirmDialog
        open={confirming}
        onOpenChange={setConfirming}
        title="Delete project?"
        description={`"${project?.name}" and all its tasks will be permanently deleted.`}
        loading={deleteMutation.isPending}
        onConfirm={() =>
          deleteMutation.mutateAsync(id).then(() => navigate('/projects')).catch(() => undefined)
        }
      />
    </div>
  )
}

function BackLink() {
  return (
    <Link
      to="/projects"
      className="mb-4 inline-flex items-center gap-1 text-sm text-muted-foreground hover:text-foreground"
    >
      <ArrowLeft className="size-4" /> All projects
    </Link>
  )
}
