import {
  Component,
  OnInit
} from '@angular/core';

import { DashboardService }
  from '../../core/services/dashboard.service';

import {
  Dashboard
} from '../../core/models/dashboard.model';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent
  implements OnInit {

  dashboard: Dashboard | null = null;

  loading = true;

  errorMessage = '';

  selectedStatus = 'All';

  selectedPriority = 'All';

  selectedDeadline = 'All';

  constructor(
    private dashboardService:
      DashboardService
  ) {}

  ngOnInit(): void {

    this.loadDashboard();

  }

  loadDashboard(): void {

    this.loading = true;

    this.errorMessage = '';

    this.dashboardService
      .getDashboard(
        this.selectedStatus,
        this.selectedPriority,
        this.selectedDeadline
      )
      .subscribe({

        next: response => {

          this.dashboard = response;

          this.loading = false;

        },

        error: error => {

          console.error(
            'Dashboard error:',
            error
          );

          this.errorMessage =
            error?.error?.message ??
            'Unable to load dashboard.';

          this.loading = false;

        }

      });
  }

  applyFilters(): void {

    this.loadDashboard();

  }

  clearFilters(): void {

    this.selectedStatus = 'All';

    this.selectedPriority = 'All';

    this.selectedDeadline = 'All';

    this.loadDashboard();

  }
}