import { Component, EventEmitter, Input, Output } from '@angular/core';
import { PasswordComplexityDirective } from '../directive/password-complexity.directive';
import { FormsModule, NgModel } from '@angular/forms';
import { PopoverAnchorDirective, PopoverComponent, TooltipsModule } from '@progress/kendo-angular-tooltip';
import { PasswordReset_WebApi } from '../WebApi/Base/PasswordReset_WebApi';
import { PasswordConfig } from '../Model/Custom/PasswordConfig';
import { PasswordConfigResult } from '../Model/Custom/PasswordConfigResult';
import { ComparePasswordDirective } from '../directive/comparepassword.directive';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'form-password',
    imports: [FormsModule, CommonModule, TooltipsModule, PasswordComplexityDirective, ComparePasswordDirective],
    providers: [PasswordReset_WebApi, PasswordComplexityDirective],
    templateUrl: './form-password.component.html',
    styleUrls: ['./form-password.component.scss']
})
export class FormPasswordComponent {
  // Output event emitter for password configuration result
  @Output() PasswordConfigResult = new EventEmitter<PasswordConfigResult>();

  // Input property to receive password configuration
  @Input() get PasswordConfiguration(): PasswordConfig | null | undefined {
    return this._passwordConfiguration;
  }
  set PasswordConfiguration(value: PasswordConfig | null | undefined) {
    if (value) {
      this._passwordConfiguration = value;
    }
  }

  // Variables to manage password-related states
  public passwordFocus: boolean = false;
  public passwordValid: boolean = false;
  public showPassword: boolean = false;
  public allowChange: boolean = false;

  // Private properties to handle password confirmation and configuration
  private _passwordConfirm: string | null | undefined = null;
  private _passwordConfiguration: PasswordConfig | null | undefined;

  // Getter and setter for password confirmation
  get passwordConfirm() {
    return this._passwordConfirm;
  }
  set passwordConfirm(value: string | null | undefined) {
    this._passwordConfirm = value;
    // Emit password configuration result
    this.PasswordConfigResult.emit({ valid: this.passwordValid && this.password == this._passwordConfirm, value: this.password })
  }

  // Getter and setter for password value
  get password() {
    return this._passwordConfiguration?.value;
  }
  set password(value: string | null | undefined) {
    if (this._passwordConfiguration) {
      this._passwordConfiguration.value = value;
    }
  }

  // Getter for password enabled state
  get passwordEnabled(): boolean {
    return !this._passwordConfiguration?.readonly;
  }

  // Placeholder based on password focus state
  get placeHolder() {
    return this.passwordFocus ? '' : '************';
  }

  // Get password complexity requirement
  get passwordRequirement() {
    return this.passwordComplexityDirective.requirement;
  }

  constructor(
    private passwordComplexityDirective: PasswordComplexityDirective,
    private passwordreset_api: PasswordReset_WebApi
  ) { }

  // Method called after component initialization
  ngAfterInit() { }

  // Toggle password visibility
  togglePasswordVisibility = (): void => {
    this.showPassword = !this.showPassword;
  }

  // Handle password focus event
  handlePasswordFocus = (password_anchor: PopoverAnchorDirective, passwordPopover: PopoverComponent): void => {
    this.passwordFocus = true;
    password_anchor.popover = passwordPopover;
    password_anchor.show();
    // Emit password configuration result
    this.PasswordConfigResult.emit({ valid: false, value: this.password })
  }

  // Handle password blur event
  handlePasswordBlur = (passwordInput: NgModel, password_anchor: PopoverAnchorDirective,
    passwordPopover: PopoverComponent, passwordUsedBeforePopover: PopoverComponent): void => {
    this.passwordFocus = false;
    this.passwordValid = false;

    if (passwordInput.invalid) {
      password_anchor.popover = passwordPopover;
    }

    console.log('passwordInput invalid', passwordInput.errors);

    if (passwordInput.invalid) {
      password_anchor.show();
    }
    else {
      password_anchor.hide();
      this.passwordUserBefore(password_anchor, passwordUsedBeforePopover);
    }
    // Emit password configuration result
    this.PasswordConfigResult.emit({ valid: false, value: this.password })
  }

  // Check if password confirm is enabled
  passwordConfirmEnabled = (passwordInput: NgModel): boolean => {
    if (passwordInput?.invalid) {
      return false;
    }
    else {
      return true;
    }
  }

  // Handle confirm password blur event
  handleConfirmPasswordBlur = (passwordConfirmInput: NgModel, password_confirm_anchor: PopoverAnchorDirective) => {
    if (!passwordConfirmInput?.invalid) {
      password_confirm_anchor.hide();
      // Emit password configuration result
      this.PasswordConfigResult.emit({ valid: this.passwordValid, value: this.password })
    }
    else {
      this.PasswordConfigResult.emit({ valid: false, value: this.password })
      password_confirm_anchor.show();
    }
  }

  // Check if password was used before
  passwordUserBefore = (password_anchor: PopoverAnchorDirective,
    passwordUsedBeforePopover: PopoverComponent) => {
    if (this.password && this.PasswordConfiguration?.checkPasswordUsage) {
      this.passwordreset_api.Password_Used_Before(this.password).subscribe({
        next: (usedBefore: boolean) => {
          if (usedBefore) {
            this.password = '';
            this.passwordConfirm = '';
            this.passwordValid = false;
            if (password_anchor && passwordUsedBeforePopover) {              
              password_anchor.popover = passwordUsedBeforePopover;
              password_anchor.show();
            }
          }
          else {
            this.passwordValid = true;
          }
          // Emit password configuration result
          this.PasswordConfigResult.emit({ valid: this.passwordValid && this.password == this._passwordConfirm, value: this.password })
        },
        error: () => {
          this.password = '';
          this.passwordConfirm = '';
          this.passwordValid = false;
        }
      });
    }
    else {
      this.passwordValid = true;
      // Emit password configuration result
      this.PasswordConfigResult.emit({ valid: this.passwordValid && this.password == this._passwordConfirm, value: this.password })
    }
  }
}
