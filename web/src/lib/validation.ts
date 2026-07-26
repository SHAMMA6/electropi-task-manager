import { z } from 'zod'
import { TASK_STATUSES } from './types'

// Client-side schemas that mirror the backend FluentValidation rules so users get instant,
// matching feedback. The server remains the source of truth and validates again.

export const projectSchema = z.object({
  name: z
    .string()
    .trim()
    .min(3, 'Name must be at least 3 characters')
    .max(100, 'Name must be at most 100 characters'),
  description: z
    .string()
    .trim()
    .max(1000, 'Description must be at most 1000 characters')
    .optional()
    .or(z.literal('')),
})

export const taskSchema = z.object({
  title: z
    .string()
    .trim()
    .min(3, 'Title must be at least 3 characters')
    .max(150, 'Title must be at most 150 characters'),
  description: z
    .string()
    .trim()
    .max(2000, 'Description must be at most 2000 characters')
    .optional()
    .or(z.literal('')),
  status: z.enum(TASK_STATUSES),
  dueDate: z.string().optional().or(z.literal('')),
})

export type ProjectFormValues = z.infer<typeof projectSchema>
export type TaskFormValues = z.infer<typeof taskSchema>
