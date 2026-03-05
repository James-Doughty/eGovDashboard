import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ForgotaccountComponent } from './forgotaccount.component';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { PasswordResetService } from '../../service/PasswordReset.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { AuthService } from '../../service/Auth.service';
import { of, throwError } from 'rxjs';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { LoginPage } from '../../Model/Custom/LoginPage';

describe('ForgotaccountComponent', () => {
  let component: ForgotaccountComponent;
  let fixture: ComponentFixture<ForgotaccountComponent>;
  let passwordResetService: jasmine.SpyObj<PasswordResetService>;
  let authService: jasmine.SpyObj<AuthService>;
  let dialog: jasmine.SpyObj<MatDialog>;

  beforeEach(async () => {
    const passwordResetSpy = jasmine.createSpyObj('PasswordResetService', ['Reset']);
    const authSpy = jasmine.createSpyObj('AuthService', [], { access_token: null, googleReCaptchaToken: null });
    const dialogSpy = jasmine.createSpyObj('MatDialog', ['open']);

    await TestBed.configureTestingModule({
      imports: [FormsModule, RouterModule.forRoot([]), MatDialogModule, NoopAnimationsModule],
      declarations: [ForgotaccountComponent],
      providers: [
        { provide: PasswordResetService, useValue: passwordResetSpy },
        { provide: AuthService, useValue: authSpy },
        { provide: MatDialog, useValue: dialogSpy }
      ]
    })
      .compileComponents();

    fixture = TestBed.createComponent(ForgotaccountComponent);
    component = fixture.componentInstance;
    passwordResetService = TestBed.inject(PasswordResetService) as jasmine.SpyObj<PasswordResetService>;
    authService = TestBed.inject(AuthService) as jasmine.SpyObj<AuthService>;
    dialog = TestBed.inject(MatDialog) as jasmine.SpyObj<MatDialog>;

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should set email', () => {
    const testEmail = 'test@example.com';
    component.email = testEmail;
    expect(component.email).toBe(testEmail);
  });

  it('should reset password when form is valid', () => {
    const mockForm = { valid: true } as NgForm;
    const token: UserToken_Model = {
      message: 'Password reset successful',
      valid: true,
      expiration: null
    };
    token.message = 'Password reset successful';
    passwordResetService.Reset.and.returnValue(of(token));

    component.resetPassword(mockForm);

    expect(component.isSubmitting).toBeTrue();
    expect(passwordResetService.Reset).toHaveBeenCalledWith(component.email);
  });

  it('should handle update response', () => {
    const token: UserToken_Model = {
      message: 'Password reset successful',
      valid: true,
      expiration: null
    };

    //component.handleUpdateResponse(token);

    expect(component.isSubmitting).toBeFalse();
    expect(dialog.open).toHaveBeenCalledWith(PopupMessageComponent, {
      data: {
        message: token.message,
        title: 'Message Sent'
      }
    });
  });

  it('should handle error response', () => {
    const errorObj = { error: 'Some error' };

    //component.handleError(errorObj);

    expect(component.isSubmitting).toBeFalse();
    expect(console.log).toHaveBeenCalledWith(errorObj);
  });

  it('should emit pageChange event on changePage call', () => {
    spyOn(component.pageChange, 'emit');
    const page = LoginPage.Login;

    component.changePage(page);

    expect(component.pageChange.emit).toHaveBeenCalledWith(page);
  });
});
