/*
TEST 7/24/2024
*/
import { Component, EventEmitter, Input, Output } from '@angular/core';

import { Iotp_Transaction_Status_Model } from '../../../Model/Base/Iotp_Transaction_Status_Model';
import { Iotp_Transaction_Status_Service } from '../../../service/Iotp_Transaction_Status.service';
import { Iotp_Transaction_Status_Filter_Model } from '../../../Model/Custom/Iotp_Transaction_Status_Filter_Model';

@Component({
    selector: 'transactions-statusfilter',
    imports: [Iotp_Transaction_Status_Service],
    templateUrl: './statusfilter.component.html',
    styleUrls: ['./statusfilter.component.scss']
})
export class StatusfilterComponent {
  private _iotp_Transaction_Status_Filter: Iotp_Transaction_Status_Filter_Model[] = [];

  @Output() statusFilterEvent: EventEmitter<Iotp_Transaction_Status_Filter_Model[]> = new EventEmitter<Iotp_Transaction_Status_Filter_Model[]>();

  @Input()
  get statusFilter() {
    return this._iotp_Transaction_Status_Filter;
  }
  set statusFilter(value: Iotp_Transaction_Status_Filter_Model[] | undefined) {
    if (value) {
      this._iotp_Transaction_Status_Filter = value;
    }
  }

  get Iotp_Transaction_Statuses() {
    return this._iotp_Transaction_Status_Filter;
  }

  constructor(private iotp_Transaction_Status_Service: Iotp_Transaction_Status_Service) {
  }

  ngOnInit() {
    if (this._iotp_Transaction_Status_Filter.length == 0) {
      this.loadStatuses();
    }
  }

  private loadStatuses() {
    this.iotp_Transaction_Status_Service.List().subscribe({
      next: (iotp_Transaction_Status: Iotp_Transaction_Status_Model[]) => {
        console.log('get Statuses', iotp_Transaction_Status);

        iotp_Transaction_Status.forEach((d) => {
          this._iotp_Transaction_Status_Filter.push({
            id: d.id,
            status_Description: d.status_Description,
            include: false
          });
        });
      },
      error: (error: any) => {
        console.error('Error fetching data:', error);
      }
    });
  }

  onIotp_Transaction_Status_Select = (event: any, iotp_Transaction_Status: Iotp_Transaction_Status_Filter_Model): void => {
    iotp_Transaction_Status.include = event.target.checked;

    this.statusFilterEvent.emit(this._iotp_Transaction_Status_Filter);
  }

  clear = () => {
    this._iotp_Transaction_Status_Filter.forEach((m) => {
      m.include = false;
    });
    this.statusFilterEvent.emit(this._iotp_Transaction_Status_Filter);
  }
}
