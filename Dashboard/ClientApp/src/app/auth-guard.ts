import { inject } from '@angular/core'; // Import the inject function for dependency injection
import { ActivatedRouteSnapshot, CanActivateFn, RouterStateSnapshot } from '@angular/router'; // Import necessary routing types
import { auth_Guard_Service } from './auth_Guard_Service'; // Import the AuthGuardService

// Define the auth_Guard as a CanActivateFn
export const auth_Guard: CanActivateFn = (next: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean => {
  // Use the inject function to get an instance of auth_Guard_Service and call its canActivate method
  return inject(auth_Guard_Service).canActivate(next, state);
}
