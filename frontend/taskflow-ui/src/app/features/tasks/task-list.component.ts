import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskService, ProjectService } from '../../core/services/api.services';
import { AuthService } from '../../core/services/auth.service';
import { Task, PagedResult, Project } from '../../shared/models/models';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.scss']
})
export class TaskListComponent implements OnInit {
  result      = signal<PagedResult<Task> | null>(null);
  projects    = signal<Project[]>([]);
  showModal   = signal(false);
  editingTask = signal<Task | null>(null);
  loading     = signal(false);

  page     = 1;
  pageSize = 10;

  filters: { search: string; status: string; priority: string; projectId: number | undefined } =
    { search: '', status: '', priority: '', projectId: undefined };

  form: {
    title: string; description: string; priority: string; status: string;
    dueDate: string; projectId: number | undefined; assignedToId: number | undefined;
  } = {
    title: '', description: '', priority: 'Medium', status: 'Todo',
    dueDate: '', projectId: undefined, assignedToId: undefined
  };

  constructor(
    private taskSvc: TaskService,
    private projectSvc: ProjectService,
    private auth: AuthService
  ) {}

  ngOnInit(): void {
    // Load projects on init so dropdown is ready when modal opens
    this.loadProjects();
    this.loadTasks();
  }

  loadProjects(): void {
    this.projectSvc.getAll({ pageSize: 100 }).subscribe({
      next: (r) => this.projects.set(r.items),
      error: (err) => console.error('Projects load error', err)
    });
  }

  loadTasks(): void {
    this.loading.set(true);
    this.taskSvc.getAll({ ...this.filters, page: this.page, pageSize: this.pageSize }).subscribe({
      next: (r) => { this.result.set(r); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  onFilter(): void { this.page = 1; this.loadTasks(); }
  prevPage(): void { if (this.page > 1) { this.page--; this.loadTasks(); } }
  nextPage(): void {
    if (this.page < (this.result()?.totalPages ?? 1)) { this.page++; this.loadTasks(); }
  }

  canManage(): boolean { return this.auth.hasRole('Admin', 'Manager'); }

  isOverdue(t: Task): boolean {
    return !!t.dueDate && new Date(t.dueDate) < new Date() && t.status !== 'Done';
  }

  openCreate(): void {
    this.editingTask.set(null);
    this.form = {
      title: '', description: '', priority: 'Medium', status: 'Todo',
      dueDate: '',
      projectId: this.projects()[0]?.id,   // pre-select first project
      assignedToId: undefined
    };
    this.showModal.set(true);
  }

  openEdit(t: Task): void {
    this.editingTask.set(t);
    this.form = {
      title: t.title, description: t.description,
      priority: t.priority, status: t.status,
      dueDate: t.dueDate ? t.dueDate.split('T')[0] : '',
      projectId: t.projectId,
      assignedToId: t.assignedToId ?? undefined
    };
    this.showModal.set(true);
  }

  closeModal(): void { this.showModal.set(false); }

  saveTask(): void {
    const et  = this.editingTask();
    const obs = et
      ? this.taskSvc.update(et.id, {
          title: this.form.title, description: this.form.description,
          priority: this.form.priority, status: this.form.status,
          dueDate: this.form.dueDate || undefined,
          assignedToId: this.form.assignedToId
        })
      : this.taskSvc.create({
          title: this.form.title, description: this.form.description,
          priority: this.form.priority,
          dueDate: this.form.dueDate || undefined,
          projectId: this.form.projectId!,
          assignedToId: this.form.assignedToId
        });

    obs.subscribe({ next: () => { this.closeModal(); this.loadTasks(); } });
  }

  updateStatus(task: Task, status: string): void {
    this.taskSvc.update(task.id, {
      title: task.title, description: task.description,
      priority: task.priority, status,
      dueDate: task.dueDate ?? undefined,
      assignedToId: task.assignedToId ?? undefined
    }).subscribe(() => this.loadTasks());
  }

  deleteTask(id: number): void {
    if (confirm('Delete this task?')) {
      this.taskSvc.delete(id).subscribe(() => this.loadTasks());
    }
  }

  priorityClass(priority: string): string {
    const map: Record<string, string> = {
      Low: 'p-low', Medium: 'p-medium', High: 'p-high', Critical: 'p-critical'
    };
    return map[priority] ?? '';
  }

  trackById(_: number, item: { id: number }): number { return item.id; }
}
