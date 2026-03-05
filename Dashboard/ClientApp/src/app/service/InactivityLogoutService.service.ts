import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { AuthService } from './Auth.service';

@Injectable({
  providedIn: 'root',
})
export class InactivityLogoutService {
  private timeout: any;
  private readonly inactivityDuration: number = 300000 * 6; // 5 minutes (in milliseconds)

  constructor(private router: Router, private authService: AuthService, private dialog: MatDialog) { }

  resetTimer(): void {
    if (this.authService.isLoggedIn) {
      console.log('clear out timer');
      clearTimeout(this.timeout);
      this.startTimer();
    }
  }

  startTimer(): void {
    if (this.authService.isLoggedIn) {
      this.timeout = setTimeout(() => {
        this.logout();
      }, this.inactivityDuration);
    }
  }

  private logout(): void {
    this.dialog.closeAll();
    // Perform any additional cleanup tasks before logging out if necessary
    // ...
    clearTimeout(this.timeout);
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;
    // Redirect the user to the logout route or perform any other logout logic
    this.router.navigate(['/logout']);
  }
}
