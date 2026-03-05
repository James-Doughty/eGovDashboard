import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'groupBy',
  standalone: true
})
export class GroupByPipe implements PipeTransform {
  transform(value: any[] | null | undefined, property: string): any[] | null | undefined {
    const grouped = [];
    if (value) {
      for (const item of value) {
        const key = item[property];
        if (!grouped[key]) {
          grouped[key] = [item];
        } else {
          grouped[key].push(item);
        }
      }
      return Object.values(grouped);
    }
    else {
      return value;
    }
  }
}
