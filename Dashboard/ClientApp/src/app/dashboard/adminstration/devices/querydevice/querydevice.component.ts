import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Processor_Model } from '../../../../Model/Base/Processor_Model';
import { DeviceService } from '../../../../service/Device.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { AccountTypeService } from '../../../../service/AccountType.service';
import { Account_Type_Model } from '../../../../Model/Base/Account_Type_Model';
import { Device_Model } from '../../../../Model/Base/Device_Model';
import { GridModule } from '@progress/kendo-angular-grid';
import * as _ from 'lodash';
import { Action_Result_Model } from '../../../../Model/Base/Action_Result_Model';
import { ConfirmationDialogComponent } from '../../../../confirmation-dialog/confirmation-dialog.component';
import { DeviceComponent } from '../device/device.component';

@Component({
    selector: 'query-device',
    imports: [CommonModule, FormsModule, PopupMessageComponent, AccountTypeService,
        GridModule, ConfirmationDialogComponent],
    templateUrl: './querydevice.component.html',
    styleUrl: './querydevice.component.scss'
})
export class QueryDeviceComponent {

  public processors: Array<Processor_Model> = [];
  public isLoading: boolean = false;
  public processing: boolean = false;
  private _account_Type_Id: number | null | undefined = null;
  public accountTypes: Array<Account_Type_Model> = [];
  private _devices: Array<Device_Model> = [];

  //Get the devices put the new devices first
  public get devices() {
    return _.orderBy(this._devices, [(o) => { return o.id || '' }], ['asc']); 
  }

  //Get the account type
  public get account_Type_Id() {
    return this._account_Type_Id;
  }
  //Set the account type
  public set account_Type_Id(id: number | null | undefined) {
    this._account_Type_Id = id;
    //Find the devices for the account type
    this.findDevices(this._account_Type_Id);
  }

  constructor(
    public dialogRef: MatDialogRef<QueryDeviceComponent>,
    private accoutTypeService: AccountTypeService,
    private deviceService: DeviceService,
    private dialog: MatDialog
  ) {    
  }

  ngOnInit() {
    this.init();
  }

  //Get the account types
  public init = (): void => {
    this.accoutTypeService.accountTypes(true, true).subscribe((results) => {
      this.accountTypes = results;
        this.isLoading = false;
    });
  }

  //Edit a devices
  public showEditDevice = (id: number): void => {
    if (id) {
      this.openDeviceDialog(id, null);
    }
  }

  // Function to delete a device
  public deleteDevice(id: number | undefined | null): void {
    const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
      data: {
        title: 'Confirmation',
        message: 'Are you sure you want to delete this device?',
        trueButton: 'Yes',
        falseButton: 'No',
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        if (id) {
          this.deviceService.delete(id).subscribe((result: Action_Result_Model) => {
            if (!result.valid) {
              this.openPopup('Failed to Delete', 'Unable to delete this record.' + result.exception);
            }
          });
        }
      }
    });
  }

  //Add a new device
  public showAddDevice = (device: Device_Model): void => {
    if (device) {
      this.openDeviceDialog(null,device);
    }
  }

  public onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  //Find the new and current devices
  public findDevices(id:  number | null | undefined) {
    if (id) {
       this.deviceService.findDevices(id).subscribe((results) => {
         this._devices = results;
         if (this._devices.length == 0) {
           this.openPopup('No Devices Found', 'There are no devices for this account type');
         }
         else {
           var newDevices = _.filter(this._devices, (d) => d.id == null);
           if (newDevices.length == 0) {
             this.openPopup('No New Devices Found', 'There are no new devices for this account type');
           }
         }
      });
    }
  }

  // Helper function to open device dialog
  private openDeviceDialog(id: number | null, device: Device_Model | null): void {
    const dialogRef = this.dialog.open(DeviceComponent, { data: { id, device } });
    dialogRef.afterClosed().subscribe((result: Action_Result_Model) => {
      if (result) {
        if (result.valid) {
          //Refresh the device that was added/edited
          if (device !== null) {
            device.id = _.clone(result.object);
          }
          else if (id) {
            var _device = _.find(this._devices, (d) => d.id == id);
            if (_device) {
              _device = _.clone(result.object);
            }
          }
        };
      }
    });
  }


  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

}
