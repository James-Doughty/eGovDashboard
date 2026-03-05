import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'firstCharacter',
  standalone: true
})
export class FirstCharacterPipe implements PipeTransform {
  transform(value: string): string {
    if (!value) {
      return '';
    }

    const separatorIndex = value.indexOf('/');
    if (separatorIndex !== -1 && separatorIndex < value.length - 1) {
      return `${value[0]}/${value[separatorIndex + 1]}`;
    } else {
      return value.charAt(0);
    }
  }
}
