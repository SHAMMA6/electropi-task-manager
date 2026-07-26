import { useMemo, useState } from 'react'
import {
  DndContext,
  DragOverlay,
  PointerSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
  type DragStartEvent,
} from '@dnd-kit/core'
import { KanbanColumn } from './KanbanColumn'
import { TaskCard } from './TaskCard'
import { useChangeTaskStatus } from '@/hooks/useTasks'
import { TASK_STATUSES, type Task, type TaskStatus } from '@/lib/types'

export function KanbanBoard({ tasks, projectId }: { tasks: Task[]; projectId: string }) {
  const [activeTask, setActiveTask] = useState<Task | null>(null)
  const changeStatus = useChangeTaskStatus()

  // Require a small drag distance before a drag starts, so clicks on the card buttons still work.
  const sensors = useSensors(useSensor(PointerSensor, { activationConstraint: { distance: 6 } }))

  const columns = useMemo(() => {
    const grouped: Record<TaskStatus, Task[]> = { ToDo: [], InProgress: [], Done: [] }
    for (const task of tasks) grouped[task.status].push(task)
    return grouped
  }, [tasks])

  function handleDragStart(event: DragStartEvent) {
    setActiveTask((event.active.data.current?.task as Task) ?? null)
  }

  function handleDragEnd(event: DragEndEvent) {
    const task = event.active.data.current?.task as Task | undefined
    setActiveTask(null)
    if (!task || !event.over) return

    const target = event.over.id as TaskStatus
    if (target === task.status) return

    changeStatus.mutate({ id: task.id, status: target, projectId })
  }

  return (
    <DndContext
      sensors={sensors}
      onDragStart={handleDragStart}
      onDragEnd={handleDragEnd}
      onDragCancel={() => setActiveTask(null)}
    >
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {TASK_STATUSES.map((status) => (
          <KanbanColumn key={status} status={status} tasks={columns[status]} />
        ))}
      </div>

      <DragOverlay>{activeTask ? <TaskCard task={activeTask} overlay /> : null}</DragOverlay>
    </DndContext>
  )
}
