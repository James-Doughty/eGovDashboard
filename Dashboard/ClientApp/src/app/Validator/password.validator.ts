import { AbstractControl, ValidatorFn } from '@angular/forms';

/**
 * Custom validator function to validate password strength.
 * It checks if the password meets the following criteria:
 * - At least 12 characters long
 * - Contains at least one uppercase letter
 * - Contains at least one lowercase letter
 * - Contains at least one numeric digit
 * - Contains at least one special character among @$!%*?&
 * 
 * @returns A validator function that returns an object with a 'passwordRequirements' key
 *          and a boolean value indicating whether the password meets the criteria,
 *          or null if the control value is empty or the password is valid.
 */
export function passwordValidator(): ValidatorFn {
  return (control: AbstractControl): { [key: string]: boolean } | null => {
    if (!control.value) {
      // If the control is empty, consider it valid (you can adjust this behavior as needed)
      return null;
    }

    // Define a regular expression for the password criteria
    const passwordRegex = /^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&-])[A-Za-z\d@$!%*?&-]{12,}$/;
    
    // Check if the control value matches the password criteria
    const isValid = passwordRegex.test(control.value);

    // Log the result of the password validation (for debugging purposes)
    console.log('password validation', isValid, control.value);

    // Return the validation result
    return isValid ? null : { 'passwordRequirements': true };
  };
}
