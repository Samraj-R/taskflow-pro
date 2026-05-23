import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import {
  Project, CreateProjectRequest, UpdateProjectRequest,
  Task, CreateTaskRequest, UpdateTaskRequest,
  PagedResult, QueryParams, TaskQueryParams, DashboardStats
} from '../../shared/models/models';
import { environment } from '../../../environments/environment';

function buildParams(q: Record<string, any>): HttpParams {
  let params = new HttpParams();
  Object.entries(q).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') {
      params = params.set(k, String(v));
    }
  });
  return params;
}

// ── Projects ──────────────────────────────────────────────────────────────────
@Injectable({ providedIn: 'root' })
export class ProjectService {
  private url = `${environment.apiUrl}/projects`;
  constructor(private http: HttpClient) {}

  getAll(q: QueryParams = {}) {
    return this.http.get<PagedResult<Project>>(this.url, { params: buildParams(q) });
  }
  getById(id: number) {
    return this.http.get<Project>(`${this.url}/${id}`);
  }
  create(r: CreateProjectRequest) {
    return this.http.post<Project>(this.url, r);
  }
  update(id: number, r: UpdateProjectRequest) {
    return this.http.put<Project>(`${this.url}/${id}`, r);
  }
  delete(id: number) {
    return this.http.delete(`${this.url}/${id}`);
  }
}

// ── Tasks ─────────────────────────────────────────────────────────────────────
@Injectable({ providedIn: 'root' })
export class TaskService {
  private url = `${environment.apiUrl}/tasks`;
  constructor(private http: HttpClient) {}

  getAll(q: TaskQueryParams = {}) {
    return this.http.get<PagedResult<Task>>(this.url, { params: buildParams(q) });
  }
  getById(id: number) {
    return this.http.get<Task>(`${this.url}/${id}`);
  }
  create(r: CreateTaskRequest) {
    return this.http.post<Task>(this.url, r);
  }
  update(id: number, r: UpdateTaskRequest) {
    return this.http.put<Task>(`${this.url}/${id}`, r);
  }
  delete(id: number) {
    return this.http.delete(`${this.url}/${id}`);
  }
}

// ── Dashboard ─────────────────────────────────────────────────────────────────
@Injectable({ providedIn: 'root' })
export class DashboardService {
  constructor(private http: HttpClient) {}
  getStats() {
    return this.http.get<DashboardStats>(`${environment.apiUrl}/dashboard/stats`);
  }
}
