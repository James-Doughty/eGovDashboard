import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Device_Model } from '../../../../Model/Base/Device_Model';
import { DeviceService } from '../../../../service/Device.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { AccountTypeService } from '../../../../service/AccountType.service';
import * as _ from 'lodash';
import { AccountTypeComponent } from '../../../account-type/account-type.component';
import { MerchantsComponent } from '../../../merchants/merchants.component';

@Component({
    selector: 'device',
    imports: [CommonModule, FormsModule, PopupMessageComponent, AccountTypeService,
        AccountTypeComponent, MerchantsComponent],
    templateUrl: './device.component.html',
    styleUrl: './device.component.scss'
})
export class DeviceComponent {

  private _device: Device_Model = {
    reference_Name: null,
    hsn: null,
    id: null,
    account_Type_Id: null,
    merchantId: null,
    terminalId: null
  };

  private _isLoading: boolean = false;
  private _isProcessing: boolean = false;
  private _isMerchantLoading: boolean = false;
  private _isAccountTypeLoading: boolean = false;
  

  public get isAccountTypeLoading() {
    return this._isAccountTypeLoading;
  }
  public set isAccountTypeLoading(value: boolean) {
    this._isAccountTypeLoading = !value;
  }

  public get isMerchantLoading() {
    return this._isMerchantLoading;
  }
  public set isMerchantLoading(value: boolean) {
    this._isMerchantLoading = !value;
  }

  public get isLoading() {
    return this._isLoading;
  }

  public get isProcessing() {
    return this._isProcessing;
  }

  public get account_Type_Id() {
    return this._device.account_Type_Id;
  }
  public set account_Type_Id(id: number | null | undefined) {
    this._device.account_Type_Id = id;
  }

  public get hsn() {
    return this._device.hsn;
  }
  public set hsn(id: string | null | undefined) {
    this._device.hsn = id;
  }

  public get referenceName() {
    return this._device.reference_Name;
  }
  public set referenceName(id: string | null | undefined) {
    this._device.reference_Name = id;
  }

  public get merchant_Id() {
    return this._device.merchantId;
  }
  public set merchant_Id(value: number | null | undefined) {
    if (value !== null && typeof value !== 'undefined' && value.toString() !== 'undefined'
      && value.toString() !== 'null') {
      this._device.merchantId = value;
    }
    else {
      this._device.merchantId = undefined;
    }
  }

  get action() {
    if (this._device.id) {
      return "Edit";
    }
    else {
      return "Add";
    }
  }

  constructor(
    public dialogRef: MatDialogRef<DeviceComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private deviceService: DeviceService,
    private dialog: MatDialog // Inject MatDialog
  ) {
  }

  ngOnInit() {
    this.init(this.data.id, this.data.device);
  }

  public init = (id: number | null | undefined, device: Device_Model | null | undefined): void => {
    this._isLoading = true;
    this._isMerchantLoading = true;
    if (id) {
      this.deviceService.by_Id(id).subscribe(
        {
          next: (device) => {
            this._device = device;
            this._isLoading = false;
          },
          error: (errors: any) => {
            this.openPopup('Device load failed', 'Unable to load device' + errors);
          }
        });
    }
    else if (device) {
      this._device = device;
      this._isLoading = false;
    }
    else {
      this._isLoading = false;
    }
  }

  public onSaveClick = (): void => {
    if (this._device) {
      this._isProcessing = true;
      this.deviceService.save(this._device).subscribe({
        next: ((results) => {
          if (results.valid) {
            this._device = _.clone(results.object);
            // Close the dialog when the user clicks the close button
            this.dialogRef.close(results);
          }
          else {
            this.openPopup('Device Save Failed', 'Save failed' + results.exception);
          }
        }),
        error: ((errors: any) => {
          this.openPopup('Device Save Failed', 'Save failed' + errors);
        })
      });
    }
  }

  public onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  private openPopup(title: string, message: string): void {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }
}
