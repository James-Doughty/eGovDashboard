import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthService } from './service/Auth.service';

// This decorator marks the class as available to be provided and injected as a dependency in the root injector
@Injectable({
  providedIn: 'root'
})
export class auth_Guard_Service { // AuthGuardService class which will implement route guarding logic

  // Inject AuthService and Router via the constructor
  constructor(private authService: AuthService, private router: Router) { }

  // Method to determine if a route can be activated
  canActivate(next: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    // Retrieve the logged-in status from AuthService
    const isLoggedIn = this.authService.isLoggedIn;

    // Log the authentication status and access token for debugging purposes
    console.log('isLoggedIn', isLoggedIn, this.authService.access_token);

    // If the user is not logged in, redirect them to the login page and return false to cancel route activation
    if (!isLoggedIn) {
      this.router.navigate(['/login']);
      return false;
    }

    // If the user is logged in, allow route activation by returning true
    return true;
  }
}
