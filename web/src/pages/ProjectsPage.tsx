import { useState } from 'react'
import { FolderPlus, Plus, Search } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Card } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { ProjectCard } from '@/features/projects/ProjectCard'
import { ProjectForm } from '@/features/projects/ProjectForm'
import { useProjects } from '@/hooks/useProjects'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'

export function ProjectsPage() {
  const [creating, setCreating] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)

  const { data, isLoading, isError } = useProjects({
    search: debouncedSearch || undefined,
    pageSize: 50,
    sort: 'createdAt_desc',
  })

  const projects = data?.items ?? []

  return (
    <div className="mx-auto max-w-6xl px-4 py-8 sm:px-6">
      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold tracking-tight">Projects</h1>
          <p className="text-sm text-muted-foreground">
            {data ? `${data.totalCount} project${data.totalCount === 1 ? '' : 's'}` : 'Loading…'}
          </p>
        </div>
        <div className="flex items-center gap-2">
          <div className="relative">
            <Search className="absolute left-2.5 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              placeholder="Search projects…"
              className="w-full pl-8 sm:w-56"
            />
          </div>
          <Button onClick={() => setCreating(true)}>
            <Plus className="size-4" /> New Project
          </Button>
        </div>
      </div>

      {isLoading && (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {Array.from({ length: 6 }).map((_, i) => (
            <Card key={i} className="flex flex-col gap-3 p-5">
              <Skeleton className="h-5 w-2/3" />
              <Skeleton className="h-10 w-full" />
              <Skeleton className="h-9 w-full" />
            </Card>
          ))}
        </div>
      )}

      {isError && (
        <Card className="p-8 text-center text-sm text-destructive">
          Could not load projects. Is the API running?
        </Card>
      )}

      {!isLoading && !isError && projects.length === 0 && (
        <Card className="flex flex-col items-center gap-3 p-12 text-center">
          <FolderPlus className="size-10 text-muted-foreground/50" />
          <div>
            <p className="font-medium">{debouncedSearch ? 'No matching projects' : 'No projects yet'}</p>
            <p className="text-sm text-muted-foreground">
              {debouncedSearch ? 'Try a different search.' : 'Create your first project to get started.'}
            </p>
          </div>
          {!debouncedSearch && (
            <Button onClick={() => setCreating(true)}>
              <Plus className="size-4" /> New Project
            </Button>
          )}
        </Card>
      )}

      {!isLoading && !isError && projects.length > 0 && (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {projects.map((project) => (
            <ProjectCard key={project.id} project={project} />
          ))}
        </div>
      )}

      <ProjectForm open={creating} onOpenChange={setCreating} />
    </div>
  )
}
