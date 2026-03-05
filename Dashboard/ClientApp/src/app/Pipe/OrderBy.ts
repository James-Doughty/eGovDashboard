import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
  name: "orderBy",
  standalone: true
})
export class OrderByPipe implements PipeTransform {
  transform(array: any[], sortBy: string, order: string = 'asc'): any[] {
    if (!array || array.length === 0) return [];

    return array.sort((a, b) => {
      const aValue = a[sortBy];
      const bValue = b[sortBy];

      if (order === 'asc') {
        return (aValue < bValue) ? -1 : (aValue > bValue) ? 1 : 0;
      } else {
        return (aValue > bValue) ? -1 : (aValue < bValue) ? 1 : 0;
      }
    });
  }
}
