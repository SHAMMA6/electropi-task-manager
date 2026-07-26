import { useState } from 'react'
import { useDraggable } from '@dnd-kit/core'
import { CSS } from '@dnd-kit/utilities'
import { CalendarClock, GripVertical, Pencil, Trash2 } from 'lucide-react'
import { Card } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { TaskForm } from './TaskForm'
import { useDeleteTask } from '@/hooks/useTasks'
import { formatDate, isOverdue } from '@/lib/format'
import { cn } from '@/lib/utils'
import type { Task } from '@/lib/types'

interface TaskCardProps {
  task: Task
  /** When true the card is a static preview rendered inside the drag overlay. */
  overlay?: boolean
}

export function TaskCard({ task, overlay = false }: TaskCardProps) {
  const [editing, setEditing] = useState(false)
  const [confirming, setConfirming] = useState(false)
  const deleteMutation = useDeleteTask()

  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: task.id,
    data: { task },
    disabled: overlay,
  })

  const overdue = isOverdue(task.dueDate, task.status === 'Done')

  const style = transform ? { transform: CSS.Translate.toString(transform) } : undefined

  return (
    <>
      <Card
        ref={setNodeRef}
        style={style}
        className={cn(
          'group flex flex-col gap-2 p-3',
          isDragging && 'opacity-40',
          overlay && 'rotate-3 shadow-xl ring-2 ring-primary/40',
        )}
      >
        <div className="flex items-start gap-1.5">
          <button
            type="button"
            className="mt-0.5 cursor-grab touch-none text-muted-foreground/50 hover:text-muted-foreground active:cursor-grabbing"
            aria-label="Drag task"
            {...attributes}
            {...listeners}
          >
            <GripVertical className="size-4" />
          </button>
          <p className="flex-1 text-sm font-medium leading-snug">{task.title}</p>
        </div>

        {task.description && (
          <p className="line-clamp-2 pl-6 text-xs text-muted-foreground">{task.description}</p>
        )}

        <div className="flex items-center justify-between pl-6">
          {task.dueDate ? (
            <Badge
              variant={overdue ? 'destructive' : 'outline'}
              className="gap-1 font-normal"
              title={overdue ? 'Overdue' : 'Due date'}
            >
              <CalendarClock className="size-3" />
              {formatDate(task.dueDate)}
            </Badge>
          ) : (
            <span className="text-xs text-muted-foreground/60">No due date</span>
          )}

          <div className="flex items-center gap-0.5 opacity-0 transition-opacity group-hover:opacity-100">
            <Button
              variant="ghost"
              size="icon"
              className="size-7"
              aria-label="Edit task"
              onPointerDown={(e) => e.stopPropagation()}
              onClick={() => setEditing(true)}
            >
              <Pencil className="size-3.5" />
            </Button>
            <Button
              variant="ghost"
              size="icon"
              className="size-7"
              aria-label="Delete task"
              onPointerDown={(e) => e.stopPropagation()}
              onClick={() => setConfirming(true)}
            >
              <Trash2 className="size-3.5 text-destructive" />
            </Button>
          </div>
        </div>
      </Card>

      <TaskForm open={editing} onOpenChange={setEditing} projectId={task.projectId} task={task} />
      <ConfirmDialog
        open={confirming}
        onOpenChange={setConfirming}
        title="Delete task?"
        description={`"${task.title}" will be permanently deleted.`}
        loading={deleteMutation.isPending}
        onConfirm={() =>
          deleteMutation
            .mutateAsync({ id: task.id, projectId: task.projectId })
            .then(() => setConfirming(false))
            .catch(() => undefined)
        }
      />
    </>
  )
}
