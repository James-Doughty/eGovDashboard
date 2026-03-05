import { Pipe, PipeTransform } from '@angular/core';
import numWords from 'num-words';


@Pipe({
  name: 'currencyToText',
  standalone: true
})
export class CurrencyToTextPipe implements PipeTransform {
  transform(value: string | number | null | undefined): string | number | null | undefined {
    if (value) {
      const parts = value.toString().split('.');
      const dollars = parseInt(parts[0]);
      const cents = parseInt(parts[1] || '0');

      const dollarsText = numWords(dollars) + ' dollars';
      const centsText = numWords(cents) + ' cents';

      const words = (dollarsText + ' and ' + centsText).split(' ');
      const resultWords = [];

      for (let i = 0; i < words.length; i++) {
        const word = words[i].toLowerCase();

        // List of words to exclude from capitalization
        const exclusions = ['dollars', 'cents', 'and'];

        // Check if the word is in the exclusions list
        const isExcluded = exclusions.includes(word);

        // Capitalize the first letter of each word unless it's an exclusion
        const capitalizedWord = isExcluded ? word : word.charAt(0).toUpperCase() + word.slice(1);

        resultWords.push(capitalizedWord);
      }

      return resultWords.join(' ');
    }
    return value;
  }
}
