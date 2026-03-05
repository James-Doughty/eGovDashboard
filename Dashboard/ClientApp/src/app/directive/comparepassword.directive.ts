import { Directive, Input } from '@angular/core';
import { NG_VALIDATORS, Validator, AbstractControl, ValidationErrors } from '@angular/forms';

/**
 * Directive to compare two password inputs for equality.
 * It validates whether the value of the associated control matches another control's value.
 */
@Directive({
  selector: '[comparePassword], [comparePasswordValidator]',
  providers: [{ provide: NG_VALIDATORS, useExisting: ComparePasswordDirective, multi: true }],
  standalone: true
})
export class ComparePasswordDirective implements Validator {
  /** The name of the control to compare the current control's value against. */
  @Input('comparePassword') comparePassword: string | null | undefined = null;

  /** Flag to enable or disable password comparison validation. */
  @Input('comparePasswordValidator') comparePasswordValidator: boolean = true;

  /**
   * Validates whether the value of the associated control matches another control's value.
   * @param control The form control to validate.
   * @returns A map of validation errors if validation fails, otherwise `null`.
   */
  validate(control: AbstractControl): ValidationErrors | null {
    if (this.comparePasswordValidator) {
      const password = control.value;
      const confirmPassword = this.comparePassword;

      if (password && confirmPassword && password !== confirmPassword) {
        return { 'passwordMismatch': true };
      }
    }
    return null;
  }
}
