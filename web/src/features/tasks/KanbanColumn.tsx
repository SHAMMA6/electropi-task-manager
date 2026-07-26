import { useDroppable } from '@dnd-kit/core'
import { TaskCard } from './TaskCard'
import { cn } from '@/lib/utils'
import { STATUS_LABELS, type Task, type TaskStatus } from '@/lib/types'

const ACCENT: Record<TaskStatus, string> = {
  ToDo: 'bg-slate-400',
  InProgress: 'bg-amber-400',
  Done: 'bg-emerald-500',
}

interface KanbanColumnProps {
  status: TaskStatus
  tasks: Task[]
}

export function KanbanColumn({ status, tasks }: KanbanColumnProps) {
  const { setNodeRef, isOver } = useDroppable({ id: status })

  return (
    <div
      ref={setNodeRef}
      className={cn(
        'flex min-h-[24rem] flex-col gap-3 rounded-xl border bg-muted/40 p-3 transition-colors',
        isOver && 'border-primary/50 bg-accent/60',
      )}
    >
      <div className="flex items-center gap-2 px-1">
        <span className={cn('size-2.5 rounded-full', ACCENT[status])} />
        <h3 className="text-sm font-semibold">{STATUS_LABELS[status]}</h3>
        <span className="ml-auto rounded-full bg-background px-2 text-xs font-medium text-muted-foreground">
          {tasks.length}
        </span>
      </div>

      <div className="flex flex-1 flex-col gap-2">
        {tasks.map((task) => (
          <TaskCard key={task.id} task={task} />
        ))}
        {tasks.length === 0 && (
          <div className="flex flex-1 items-center justify-center rounded-lg border border-dashed py-8 text-xs text-muted-foreground">
            Drop tasks here
          </div>
        )}
      </div>
    </div>
  )
}
