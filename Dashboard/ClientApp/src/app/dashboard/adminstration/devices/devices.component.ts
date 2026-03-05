import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GridModule } from '@progress/kendo-angular-grid';
import { Grid_DevicesService } from '../../../service/Grid_Devices';
import { Grid_Devices_Model } from '../../../Model/Base/Grid_Devices_Model';
import { DeviceComponent } from './device/device.component';
import { ConfirmationDialogComponent } from '../../../confirmation-dialog/confirmation-dialog.component';
import { DeviceService } from '../../../service/Device.service';
import { Action_Result_Model } from '../../../Model/Base/Action_Result_Model';
import { PopupMessageComponent } from '../../../popup-message/popup-message.component';
import { QueryDeviceComponent } from './querydevice/querydevice.component';
import * as _ from 'lodash';
import { SecurityService } from '../../../service/Security.service';
import { AccountTypeComponent } from '../../account-type/account-type.component';
import { TerminalComponent } from './terminal/terminal.component';

@Component({
    selector: 'devices',
    imports: [CommonModule, FormsModule, GridModule, ConfirmationDialogComponent, PopupMessageComponent, Grid_DevicesService,
        DeviceService, SecurityService, AccountTypeComponent, TerminalComponent],
    templateUrl: './devices.component.html',
    styleUrls: ['./devices.component.scss']
})
export class DevicesComponent implements OnInit {
  public devices: Grid_Devices_Model[] | null = null;
  private _reference_Name: string | undefined = undefined;
  private _hsn: string | undefined = undefined;
  private _account_Type_Id: number | undefined = undefined;
  public isLoading: boolean = false;

  //Get the account type
  public get account_Type_Id() {
    return this._account_Type_Id;
  }
  //Set the account type
  public set account_Type_Id(id: number | undefined) {
    var hasChange = this._account_Type_Id !== id;
    if (id !== null && typeof id !== 'undefined' && id.toString() !== 'undefined') {
      this._account_Type_Id = id;
    }
    else {
      this._account_Type_Id = undefined;
    }
    if (hasChange) {
      this.devices_search();
    }
  }

  constructor(
    private dialog: MatDialog,
    private grid_DevicesService: Grid_DevicesService,
    private deviceService: DeviceService,
    private securityService: SecurityService
  ) { }

  ngOnInit(): void {
    // Initial search for devices when component initializes
    this.init();
  }

  //Get the account types
  public init = (): void => {
    this.isLoading = true;
    this.devices_search();      
  }

  // Getter and setter for reference name property
  public get reference_Name(): string | undefined {
    return this._reference_Name;
  }

  public set reference_Name(value: string | undefined) {
    this._reference_Name = value;
    // Trigger search whenever reference name changes
    this.devices_search();
  }

  // Getter and setter for HSN property
  public get hsn(): string | undefined {
    return this._hsn;
  }

  public set hsn(value: string | undefined) {
    this._hsn = value;
    // Trigger search whenever HSN changes
    this.devices_search();
  }

  // Function to search for devices
  private devices_search(): void {
    this.grid_DevicesService.devices(this.hsn, this.reference_Name, this.account_Type_Id).subscribe((results) => {
      this.devices = results;
      this.isLoading = false;
    });
  }

  // Function to open dialog for editing device
  public showEditDevice(id: number | undefined | null): void {
    if (id) {
      this.openDeviceDialog(id);
    }
  }

  public showTerminal(id: number | undefined | null): void {
    if (id) {
      const dialogRef = this.dialog.open(TerminalComponent, { data: { id } });
      dialogRef.afterClosed().subscribe(result => {
        this.devices_search(); // Refresh devices list after dialog closes
      });      
    }
  }

  // Function to open dialog for adding a new device
  public showAddDevice(): void {
    this.openDeviceDialog(null);
  }

  // Function to open dialog for adding a new device
  public showQueryDevice() {
    this.openQueryDevice();
  }

  // Helper function to open device dialog
  private openQueryDevice(): void {
    const dialogRef = this.dialog.open(QueryDeviceComponent);
    dialogRef.afterClosed().subscribe(result => {
        this.devices_search(); // Refresh devices list after dialog closes
    });
  }

  // Helper function to open device dialog
  private openDeviceDialog(id: number | null): void {
    const dialogRef = this.dialog.open(DeviceComponent, { data: { id } });
    dialogRef.afterClosed().subscribe(result => {
        this.devices_search(); // Refresh devices list after dialog closes
    });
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
            this.devices_search();
            if (!result.valid) {
              this.openPopup('Failed to Delete', 'Unable to delete this record.' + result.exception);
            }
          });
        }
      }
    });
  }

  // Helper function to open popup message
  private openPopup(title: string, message: string): void {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

  // Lifecycle hook for after the view has been checked
  ngAfterViewChecked() {
    this.securityService.apply(); // Apply security settings
  }

}
