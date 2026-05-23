import { Component, OnInit, signal, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../core/services/api.services';
import { DashboardStats } from '../../shared/models/models';

declare const Chart: any;

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  @ViewChild('statusChart')   statusChartRef!: ElementRef;
  @ViewChild('priorityChart') priorityChartRef!: ElementRef;
  @ViewChild('progressChart') progressChartRef!: ElementRef;

  stats   = signal<DashboardStats | null>(null);
  loading = signal(true);
  statCards = signal<{ label: string; value: number; color: string; icon: string }[]>([]);

  constructor(private dashSvc: DashboardService) {}

  ngOnInit(): void {
    this.dashSvc.getStats().subscribe({
      next: (data) => {
        this.stats.set(data);
        this.loading.set(false);
        this.statCards.set([
          { label: 'Total Projects',  value: data.totalProjects,  color: '#6366f1', icon: '▣' },
          { label: 'Active Projects', value: data.activeProjects, color: '#10b981', icon: '▲' },
          { label: 'Total Tasks',     value: data.totalTasks,     color: '#3b82f6', icon: '✦' },
          { label: 'Completed',       value: data.completedTasks, color: '#22c55e', icon: '✔' },
          { label: 'Overdue',         value: data.overdueTasks,   color: '#ef4444', icon: '⚠' },
          { label: 'My Open Tasks',   value: data.myOpenTasks,    color: '#f59e0b', icon: '◉' },
        ]);
        setTimeout(() => this.renderCharts(data), 100);
      },
      error: () => this.loading.set(false)
    });
  }

  private renderCharts(data: DashboardStats): void {
    if (typeof Chart === 'undefined') {
      const s = document.createElement('script');
      s.src = 'https://cdn.jsdelivr.net/npm/chart.js@4/dist/chart.umd.min.js';
      s.onload = () => this.drawCharts(data);
      document.head.appendChild(s);
    } else {
      this.drawCharts(data);
    }
  }

  private drawCharts(data: DashboardStats): void {
    new Chart(this.statusChartRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: data.tasksByStatus.map(s => s.status),
        datasets: [{
          data: data.tasksByStatus.map(s => s.count),
          backgroundColor: ['#94a3b8', '#3b82f6', '#f59e0b', '#22c55e'],
          borderWidth: 0
        }]
      },
      options: { plugins: { legend: { position: 'bottom' } }, cutout: '60%' }
    });

    new Chart(this.priorityChartRef.nativeElement, {
      type: 'bar',
      data: {
        labels: data.tasksByPriority.map(p => p.priority),
        datasets: [{
          label: 'Tasks',
          data: data.tasksByPriority.map(p => p.count),
          backgroundColor: ['#94a3b8', '#3b82f6', '#f59e0b', '#ef4444'],
          borderRadius: 6
        }]
      },
      options: {
        plugins: { legend: { display: false } },
        scales: { y: { beginAtZero: true, ticks: { stepSize: 1 } } }
      }
    });

    new Chart(this.progressChartRef.nativeElement, {
      type: 'bar',
      data: {
        labels: data.projectProgress.map(p => p.projectName),
        datasets: [
          { label: 'Completed', data: data.projectProgress.map(p => p.completed),           backgroundColor: '#6366f1', borderRadius: 4 },
          { label: 'Remaining', data: data.projectProgress.map(p => p.total - p.completed), backgroundColor: '#e2e8f0', borderRadius: 4 }
        ]
      },
      options: {
        plugins: { legend: { position: 'bottom' } },
        scales: { x: { stacked: true }, y: { stacked: true, beginAtZero: true } }
      }
    });
  }
}
