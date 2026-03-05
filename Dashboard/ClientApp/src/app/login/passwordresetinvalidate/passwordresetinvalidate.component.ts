/*
 TESTED 6/14/2024
*/
import { Component } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { PasswordResetService } from '../../service/PasswordReset.service';
import { catchError, of, switchMap, tap } from 'rxjs';
import { AuthService } from '../../service/Auth.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { FormsModule } from '@angular/forms';


@Component({
    selector: 'passwordresetinvalidate',
    imports: [FormsModule, RouterModule, MatDialogModule, PasswordResetService],
    templateUrl: './passwordresetinvalidate.component.html',
    styleUrls: ['./passwordresetinvalidate.component.scss']
})
export class PasswordResetInvalidateComponent {
  private _validtoken: boolean | undefined | null = false;
  private _isLoading: boolean | null = false;

  constructor(private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private passwordResetService: PasswordResetService,
    private dialog: MatDialog) { }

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
        return this.passwordResetService.InvalidateToken(id).pipe(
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
    this.showResults(userToken.message, userToken.valid ? "Link Invalidated" : "Error", true);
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
