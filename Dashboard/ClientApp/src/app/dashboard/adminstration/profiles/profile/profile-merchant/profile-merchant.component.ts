import { Component, ElementRef, EventEmitter, Inject, Input, Output, ViewChild } from '@angular/core';
import { MerchantService } from '../../../../../service/Merchant.service';
import { Merchant_Model } from '../../../../../Model/Base/Merchant_Model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Profile_Details_Merchant_Model } from '../../../../../Model/Base/Profile_Details_Merchant_Model';
import * as _ from 'lodash-es';
import { MatIcon } from '@angular/material/icon';
import { MatCheckbox } from '@angular/material/checkbox';
import { finalize } from 'rxjs';
import { MAT_DIALOG_DATA, MatDialogActions, MatDialogContent, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

@Component({
    selector: 'profile-merchant',
    imports: [MerchantService, CommonModule, FormsModule, MatIcon, MatCheckbox, MatDialogActions, MatDialogContent],
    templateUrl: './profile-merchant.component.html',
    styleUrl: './profile-merchant.component.scss'
})
export class ProfileMerchantComponent {
  @ViewChild('dialogContainer', { static: true }) dialogContainer!: ElementRef;

  private _user_merchants: Array<Merchant_Model> = [];
  public merchants: Array<Merchant_Model> = [];
  public current_merchants: Array<Profile_Details_Merchant_Model> = [];
  public isLoading: boolean = false;
  public filter: string = '';

  public user_merchants_filter() {
    const filteredMerchants = this._user_merchants.filter((merchant) => {
      if (this.filter === null || this.filter === undefined || this.filter === '') {
        return true;
      }
      return merchant.merchant_Name?.toLowerCase().includes(this.filter?.toLowerCase());
    });

    return filteredMerchants || [];
  }

  constructor(
    public dialogRef: MatDialogRef<ProfileMerchantComponent>,
    @Inject(MAT_DIALOG_DATA) public data: {
      profileId: string,
      merchants: Array<Profile_Details_Merchant_Model>
    },
    private merchantService: MerchantService) {
  }

  ngOnInit() {
    this.current_merchants = JSON.parse(JSON.stringify(this.merchants));
  }

  ngAfterViewInit(): void {
    // Defer setting the dialog size until after the merchants have loaded
    this.loadMerchants().then(() => {
      setTimeout(() => {
        this.setDialogSize();
      }, 0);
    });
  }

  private loadMerchants(): Promise<void> {
    this.isLoading = true;
    return new Promise((resolve) => {
      this.merchantService.by_User_Id().pipe(
        finalize(() => {
          this.isLoading = false;
          resolve();
        })
      ).subscribe(results => {
        this._user_merchants = results;
      });
    });
  }

  private setDialogSize(): void {
    const initialWidth = this.dialogContainer.nativeElement.offsetWidth;
    const initialHeight = this.dialogContainer.nativeElement.offsetHeight;
    this.dialogRef.updateSize(`${initialWidth}px`, `${initialHeight}px`);
  }

  public isMerchantSelected(id: number | undefined | null) {
    return _.find(this.merchants, (m) => m.id === id);
  }

  public changeMerchantAccess(id: number | undefined | null) {
    var m = _.find(this.merchants, (m) => m.id === id);

    if (m) {
      _.remove(this.merchants, (m) => m.id === id);
    }
    else {
      var cm = _.find(this._user_merchants, (m) => m.id === id);
      if (cm) {
        this.merchants.push({
          id: cm?.id,
          merchant_Name: cm?.merchant_Name,
          mid: cm?.mid,
          other_Number: null,
          short_Name: null,
          state_Orginization: null,
          address: cm?.address,
	        address2: cm?.address2,
	        city: cm?.city,
	        state: cm?.state,
	        zip: cm?.zip
        });
      }
    }
  }

  public close() {
    this.dialogRef.close();
  }

  public update() {
    this.dialogRef.close({ merchants: this.merchants });
  }

}
