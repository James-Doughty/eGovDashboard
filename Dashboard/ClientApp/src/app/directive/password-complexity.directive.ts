import { Directive, ElementRef, Input, NgModule, Renderer2 } from '@angular/core';
import { AbstractControl, NG_VALIDATORS, Validator } from '@angular/forms';
import { passwordValidator } from '../Validator/password.validator';

/**
 * Directive to enforce password complexity requirements on an input field.
 * It validates whether the value of the associated control meets the specified complexity criteria.
 */
@Directive({
  selector: '[passwordComplexity]',
  providers: [
    {
      provide: NG_VALIDATORS,
      useExisting: PasswordComplexityDirective,
      multi: true,
    },
  ],
  standalone: true
})
export class PasswordComplexityDirective implements Validator {
  /** Flag to enable or disable password complexity validation. */
  @Input('passwordComplexity') passwordComplexity: boolean | undefined = true;

  /** The requirement message for the password complexity. */
  public requirement = 'Password must be 12 characters long and include special characters, uppercase, and lowercase letters.';

  constructor(private el: ElementRef, private renderer: Renderer2) { }

  /**
   * Validates whether the value of the associated control meets the specified password complexity criteria.
   * @param control The form control to validate.
   * @returns A map of validation errors if validation fails, otherwise `null`.
   */
  validate(control: AbstractControl): { [key: string]: any } | null {
    if (this.passwordComplexity) {
      return passwordValidator()(control);
    }
    return null;
  }
}
