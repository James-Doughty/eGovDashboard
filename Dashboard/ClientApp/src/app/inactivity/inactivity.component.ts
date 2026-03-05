import { Component, HostListener } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../service/Auth.service';
import { MatDialog } from '@angular/material/dialog';
import { ConfigurationService } from '../service/Configuration.service';

@Component({
    selector: 'inactivity',
    imports: [],
    templateUrl: './inactivity.component.html',
    styleUrl: './inactivity.component.scss'
})
export class InactivityComponent {
  @HostListener('document:mousemove', ['$event'])
  onMouseMove(e: any) {
    this.resetTimer();
  }

  private inactivityTimeout: any;
  private logoutTime = Date.now() + 5 * 60 * 1000; // 15 minutes in milliseconds
  private inactivityTimeoutSetting?: number = undefined;

  public showWarning = false;
  public countdownTime: number = 0;

  constructor(private router: Router, private authService: AuthService, private dialog: MatDialog, private configuration: ConfigurationService) {
    this.updateCountdown();
  }


  ngOnInit() {
    this.resetTimer();
  }

  ngOnDestroy() {
    clearTimeout(this.inactivityTimeout);
  }

  resetTimer = () => {
    clearTimeout(this.inactivityTimeout);

    if (this.inactivityTimeoutSetting == null) {
      this.configuration.getInactivityTimeout().subscribe((s) => {
        if (s.timeout != null) {
          this.inactivityTimeoutSetting = s.timeout;
          this.resetTimer();
        }
      });
    }
    if (this.inactivityTimeoutSetting == null) {
      this.logoutTime = Date.now() + 5 * 60 * 1000;
    }
    else {
      this.logoutTime = Date.now() + this.inactivityTimeoutSetting;
    }
    
    this.inactivityTimeout = setInterval(() => this.updateCountdown(), 1000);
    this.updateCountdown();
  };

  updateCountdown() {
    const timeLeft = Math.ceil((this.logoutTime - Date.now()) / 1000);
    this.countdownTime = Math.max(timeLeft, 0);

    if (this.countdownTime <= 0) {
      this.logout()
    }
    else if (this.countdownTime <= 60) {
        this.showWarning = true;
    } else {
      this.showWarning = false;      
    }
  }
  private logout(): void {

    this.dialog.closeAll();
    // Perform any additional cleanup tasks before logging out if necessary
    // ...
    clearTimeout(this.inactivityTimeout);
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;
    // Redirect the user to the logout route or perform any other logout logic
    this.router.navigate(['/logout']);
  }
}
