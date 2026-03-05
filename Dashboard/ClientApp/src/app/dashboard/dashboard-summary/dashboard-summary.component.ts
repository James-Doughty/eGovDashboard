/*
 TESTED 6/27/2024
*/
import { Component } from '@angular/core';
import { DashboardService } from '../../service/Dashboard.service';
import { Dashboard_Model } from '../../Model/Base/Dashboard_Model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'dashboard-summary',
    imports: [CommonModule, FormsModule, DashboardService],
    templateUrl: './dashboard-summary.component.html',
    styleUrl: './dashboard-summary.component.scss'
})
export class DashboardSummaryComponent {

  public dashboard: Dashboard_Model | null = null;

  public get Processed_Today() {
    return this.dashboard?.today;
  }

  public get Processed_Yesterday() {
    return this.dashboard?.previous_Day_Settlement;
  }

  public get Processed_Month() {
    return this.dashboard?.month;
  }

  public get Processed_Year() {
    return this.dashboard?.fiscal_Year;
  }

  public constructor(private dashboardService: DashboardService) {

  }

  ngOnInit() {
    this.dashboardService.dashboard().subscribe((result) => {
      this.dashboard = result;
    });
  }


}
