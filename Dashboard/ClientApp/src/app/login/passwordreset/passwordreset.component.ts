/*
TESTED 6/13/2024
*/
import { Component } from '@angular/core';

import { FormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { PasswordResetService } from '../../service/PasswordReset.service';
import { PasswordComplexityDirective } from '../../directive/password-complexity.directive';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { AuthService } from '../../service/Auth.service';
import { catchError, of, switchMap, tap } from 'rxjs';

@Component({
    selector: 'passwordreset',
    imports: [FormsModule, RouterModule, MatDialogModule, PasswordResetService, PasswordComplexityDirective],
    providers: [Validators],
    templateUrl: './passwordreset.component.html',
    styleUrls: ['./passwordreset.component.scss']
})
export class PasswordresetComponent {
  private _validtoken: boolean | undefined | null = false;
  private _isLoading: boolean | null = false;
  private _password: string = "";
  private _confirm_password = "";
  public password_entered: boolean = false;
  public confirm_password_entered: boolean = false;

  constructor(private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private passwordResetService: PasswordResetService,
    private dialog: MatDialog) { }

  public get confirm_password() {
    return this._confirm_password;
  }
  public set confirm_password(value: string) {
    this._confirm_password = value;
  }

  public get password() {
    return this._password;
  }
  public set password(value: string) {
    this._password = value;
  }

  public get validtoken() {
    return this._validtoken;
  }

  public get isLoading() {
    return this._isLoading;
  }

  //Get the token from the query string and validate it
  ngOnInit(): void {
    this.route.params.pipe(
      tap(() => {
        this._isLoading = true;
        this.authService.access_token = null;
      }),
      switchMap(params => {
        const id = params['id'];
        return this.passwordResetService.ValidateToken(id).pipe(
          tap((userToken: UserToken_Model) => this.handleResponse(userToken)),
          catchError(() => {
            this.handleGenericError();
            return of(null);
          })
        );
      })
    ).subscribe();
  }

  //Get the results
  private handleResponse(userToken: UserToken_Model) {
    this._validtoken = userToken.valid;
    this._isLoading = false;
    if (!this._validtoken) {
      this.showResults(userToken.message, userToken.valid ? "Message Sent" : "Error", true);
    }
  }

  //Display a message that the link is expired
  private handleGenericError() {
    this._isLoading = false;
    let userToken: UserToken_Model = {
      message: "This link has expired or invalid",
      valid: false,
      expiration: new Date()
    };
    this.showResults(userToken.message, "Error", true);
  }

  //Reset the password if the password hasn't been used before
  public password_reset(): void {
    this.passwordResetService.Password_Used_Before(this.password).pipe(
      tap((usedBefore: boolean) => this.update_password(usedBefore)),
      catchError(() => of(null))
    ).subscribe();
  }

  //Update the password if it valid
  public update_password(usedBefore: boolean): void {
    if (usedBefore) {
      const userToken: UserToken_Model = {
        message: "This password has been used before, please enter a new password.",
        valid: false,
        expiration: new Date()
      };
      this.showResults(userToken.message, "Message", false);
    } else {
      this.passwordResetService.Update_Password(this.password).pipe(
        tap(() => this.router.navigate(['/'])),
        catchError(() => of(null))
      ).subscribe();
    }
  }

  //Show the results of the password update
  private showResults(message: string | null | undefined, title: string, redirect: boolean): void {
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: {
        message: message,
        title: title
      }
    });

    dialogRef.afterClosed().subscribe(() => {
      if (redirect) {
        this.router.navigate(['/']);
      }
    });
  }
}
