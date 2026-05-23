// ── Auth ──────────────────────────────────────────────────────────────────────
export interface LoginRequest    { email: string; password: string; }
export interface RegisterRequest { fullName: string; email: string; password: string; role?: string; }
export interface AuthResponse    { token: string; fullName: string; email: string; role: string; userId: number; }

// ── Pagination ────────────────────────────────────────────────────────────────
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface QueryParams {
  page?: number;
  pageSize?: number;
  search?: string;
  sortBy?: string;
  sortDesc?: boolean;
}

// ── Project ───────────────────────────────────────────────────────────────────
export interface Project {
  id: number;
  name: string;
  description: string;
  status: 'Active' | 'OnHold' | 'Completed' | 'Archived';
  startDate: string;
  endDate?: string;
  ownerName: string;
  taskCount: number;
  completedTaskCount: number;
}

export interface CreateProjectRequest {
  name: string;
  description: string;
  startDate: string;
  endDate?: string;
}

export interface UpdateProjectRequest {
  name: string;
  description: string;
  status: string;
  endDate?: string;
}

// ── Task ──────────────────────────────────────────────────────────────────────
export interface Task {
  id: number;
  title: string;
  description: string;
  priority: 'Low' | 'Medium' | 'High' | 'Critical';
  status: 'Todo' | 'InProgress' | 'InReview' | 'Done';
  dueDate?: string;
  createdAt: string;
  completedAt?: string;
  projectId: number;
  projectName: string;
  assignedToId?: number;
  assignedToName?: string;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  priority: string;
  dueDate?: string;
  projectId: number;
  assignedToId?: number;
}

export interface UpdateTaskRequest {
  title: string;
  description: string;
  priority: string;
  status: string;
  dueDate?: string;
  assignedToId?: number;
}

export interface TaskQueryParams extends QueryParams {
  status?: string;
  priority?: string;
  projectId?: number;
  assignedToId?: number;
}

// ── Dashboard ─────────────────────────────────────────────────────────────────
export interface DashboardStats {
  totalProjects: number;
  activeProjects: number;
  totalTasks: number;
  completedTasks: number;
  overdueTasks: number;
  myOpenTasks: number;
  tasksByStatus:   { status: string;   count: number }[];
  tasksByPriority: { priority: string; count: number }[];
  projectProgress: { projectName: string; total: number; completed: number }[];
}
