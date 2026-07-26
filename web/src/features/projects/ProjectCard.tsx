import { useState } from 'react'
import { Link } from 'react-router-dom'
import { ArrowRight, ListChecks, Pencil, Trash2 } from 'lucide-react'
import { Card } from '@/components/ui/card'
import { Button, buttonVariants } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { cn } from '@/lib/utils'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { ProjectForm } from './ProjectForm'
import { useDeleteProject } from '@/hooks/useProjects'
import { formatDate } from '@/lib/format'
import type { Project } from '@/lib/types'

export function ProjectCard({ project }: { project: Project }) {
  const [editing, setEditing] = useState(false)
  const [confirming, setConfirming] = useState(false)
  const deleteMutation = useDeleteProject()

  return (
    <Card className="flex flex-col gap-3 p-5 transition-shadow hover:shadow-md">
      <div className="flex items-start justify-between gap-2">
        <Link
          to={`/projects/${project.id}`}
          className="text-lg font-semibold leading-tight hover:text-primary hover:underline"
        >
          {project.name}
        </Link>
        <Badge variant="secondary" className="shrink-0 gap-1">
          <ListChecks className="size-3" />
          {project.taskCount}
        </Badge>
      </div>

      <p className="line-clamp-2 min-h-[2.5rem] text-sm text-muted-foreground">
        {project.description || 'No description'}
      </p>

      <div className="mt-1 flex items-center justify-between">
        <span className="text-xs text-muted-foreground">Created {formatDate(project.createdAt)}</span>
        <div className="flex items-center gap-1">
          <Button variant="ghost" size="icon" aria-label="Edit project" onClick={() => setEditing(true)}>
            <Pencil className="size-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon"
            aria-label="Delete project"
            onClick={() => setConfirming(true)}
          >
            <Trash2 className="size-4 text-destructive" />
          </Button>
        </div>
      </div>

      <Link
        to={`/projects/${project.id}`}
        className={cn(buttonVariants({ variant: 'secondary' }), 'justify-between')}
      >
        Open board <ArrowRight className="size-4" />
      </Link>

      <ProjectForm open={editing} onOpenChange={setEditing} project={project} />
      <ConfirmDialog
        open={confirming}
        onOpenChange={setConfirming}
        title="Delete project?"
        description={`"${project.name}" and all its tasks will be permanently deleted.`}
        loading={deleteMutation.isPending}
        onConfirm={() =>
          deleteMutation.mutateAsync(project.id).then(() => setConfirming(false)).catch(() => undefined)
        }
      />
    </Card>
  )
}
