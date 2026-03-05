import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'phoneNumber',
  standalone: true
})
export class PhoneNumberPipe implements PipeTransform {
  transform(value: string | null | undefined): string {
    if (!value) {
      return "";
    }
    // Remove all non-digit characters from the input value
    const cleanedNumber = value.replace(/\D/g, '');

    // Apply the desired formatting
    const formattedNumber = this.formatPhoneNumber(cleanedNumber);

    return formattedNumber;
  }

  private formatPhoneNumber(value: string): string {
    // Remove any non-digit characters from the input
    const phoneNumber = value.replace(/\D/g, '');

    // If the phone number length is less than 10, return the original value
    if (phoneNumber.length !== 10) {
      return value;
    }

    // Format the phone number in (XXX) XXX-XXXX format
    const areaCode = phoneNumber.slice(0, 3);
    const firstPart = phoneNumber.slice(3, 6);
    const secondPart = phoneNumber.slice(6, 10);

    let formattedPhoneNumber = `(${areaCode}) ${firstPart}-${secondPart}`;

    return formattedPhoneNumber;
  }
}
