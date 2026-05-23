import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProjectService } from '../../core/services/api.services';
import { AuthService } from '../../core/services/auth.service';
import { Project, PagedResult } from '../../shared/models/models';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './project-list.component.html',
  styleUrls: ['./project-list.component.scss']
})
export class ProjectListComponent implements OnInit {
  result         = signal<PagedResult<Project> | null>(null);
  showModal      = signal(false);
  editingProject = signal<Project | null>(null);
  loading        = signal(false);

  page     = 1;
  pageSize = 8;
  search   = '';
  sortBy   = '';

  form: {
    name: string; description: string; status: string;
    startDate: string; endDate: string;
  } = { name: '', description: '', status: 'Active', startDate: '', endDate: '' };

  constructor(
    private projectSvc: ProjectService,
    private auth: AuthService
  ) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.projectSvc.getAll({
      page: this.page, pageSize: this.pageSize,
      search: this.search, sortBy: this.sortBy
    }).subscribe({
      next: (r) => { this.result.set(r); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  onSearch(): void { this.page = 1; this.load(); }
  prevPage(): void { if (this.page > 1) { this.page--; this.load(); } }
  nextPage(): void {
    if (this.page < (this.result()?.totalPages ?? 1)) { this.page++; this.load(); }
  }

  canManage(): boolean { return this.auth.hasRole('Admin', 'Manager'); }
  isAdmin(): boolean   { return this.auth.hasRole('Admin'); }

  getProgress(p: Project): number {
    return p.taskCount ? Math.round((p.completedTaskCount / p.taskCount) * 100) : 0;
  }

  openCreate(): void {
    this.editingProject.set(null);
    this.form = {
      name: '', description: '', status: 'Active',
      startDate: new Date().toISOString().split('T')[0], endDate: ''
    };
    this.showModal.set(true);
  }

  openEdit(p: Project): void {
    this.editingProject.set(p);
    this.form = {
      name: p.name,
      description: p.description,
      status: p.status,
      startDate: p.startDate ? p.startDate.split('T')[0] : '',
      endDate: p.endDate   ? p.endDate.split('T')[0]   : ''
    };
    this.showModal.set(true);
  }

  closeModal(): void { this.showModal.set(false); }

  saveProject(): void {
    const ep  = this.editingProject();
    const obs = ep
      ? this.projectSvc.update(ep.id, {
          name: this.form.name,
          description: this.form.description,
          status: this.form.status,
          endDate: this.form.endDate || undefined
        })
      : this.projectSvc.create({
          name: this.form.name,
          description: this.form.description,
          startDate: this.form.startDate,
          endDate: this.form.endDate || undefined
        });

    obs.subscribe({ next: () => { this.closeModal(); this.load(); } });
  }

  deleteProject(id: number): void {
    if (confirm('Delete this project and all its tasks?')) {
      this.projectSvc.delete(id).subscribe(() => this.load());
    }
  }

  statusClass(status: string): string {
    const map: Record<string, string> = {
      Active: 'badge-active', OnHold: 'badge-onhold',
      Completed: 'badge-completed', Archived: 'badge-archived'
    };
    return map[status] ?? '';
  }

  trackById(_: number, item: { id: number }): number { return item.id; }
}
