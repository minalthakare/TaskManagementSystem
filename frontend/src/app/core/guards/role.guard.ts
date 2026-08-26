import { Injectable } from '@angular/core';
import {
  CanActivate,
  ActivatedRouteSnapshot,
  RouterStateSnapshot,
  Router
} from '@angular/router';

import { AuthService }
  from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ): boolean {

    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return false;
    }

    const allowedRoles =
      route.data['roles'] as string[];

    const currentRole =
      this.authService.getRole();

    if (
      currentRole &&
      allowedRoles.includes(currentRole)
    ) {
      return true;
    }

    // User doesn't have permission
    this.router.navigate(['/dashboard']);

    return false;
  }
}