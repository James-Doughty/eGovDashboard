import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'month',
    imports: [FormsModule, CommonModule],
    templateUrl: './month.component.html',
    styleUrl: './month.component.scss'
})
export class MonthComponent {
  months = [
    { name: 'Jan', value: 1 },
    { name: 'Feb', value: 2 },
    { name: 'Mar', value: 3 },
    { name: 'Apr', value: 4 },
    { name: 'May', value: 5 },
    { name: 'Jun', value: 6 },
    { name: 'Jul', value: 7 },
    { name: 'Aug', value: 8 },
    { name: 'Sep', value: 9 },
    { name: 'Oct', value: 10 },
    { name: 'Nov', value: 11 },
    { name: 'Dec', value: 12 }
  ];

  @Output() selectedMonthChange = new EventEmitter<number | null | undefined>();
  @Input() selectedMonth: number | null | undefined = 1; // Input for initial value

  ngOnInit() {
  }

  onMonthChange() {
    this.selectedMonthChange.emit(this.selectedMonth);
  }
}
