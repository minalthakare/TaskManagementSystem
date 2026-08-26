import { Component } from '@angular/core';
import { Router } from '@angular/router';

import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.scss']
})
export class LayoutComponent {

  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  get role(): string | null {
    return this.authService.getRole();
  }

  get isAdmin(): boolean {
    return this.role === 'Admin';
  }

  get isManager(): boolean {
    return this.role === 'Manager';
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}