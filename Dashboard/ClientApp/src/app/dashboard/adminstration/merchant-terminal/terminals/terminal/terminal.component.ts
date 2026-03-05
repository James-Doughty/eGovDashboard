import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { Terminal_Model } from '../../../../../Model/Base/Terminal_Model';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { DepositTypeComponent } from '../../../../deposit-type/deposit-type.component';
import { AccountTypeComponent } from '../../../../account-type/account-type.component';
import { MerchantsComponent } from '../../../../merchants/merchants.component';
import { TerminalService } from '../../../../../service/Terminal.service';
import { catchError, Observable, of, switchMap } from 'rxjs';
import { PopupMessageComponent } from '../../../../../popup-message/popup-message.component';
import * as _ from 'lodash-es'; // Import lodash library

@Component({
    selector: 'terminal',
    imports: [CommonModule, FormsModule, InputsModule, TerminalService, DepositTypeComponent,
        AccountTypeComponent, MerchantsComponent, PopupMessageComponent],
    templateUrl: './terminal.component.html',
    styleUrls: ['./terminal.component.scss']
})
export class TerminalComponent {
  private _updateTID: boolean = false;

  // Initialize terminal_model properties
  private terminal_model: Terminal_Model = {
    activity: '',
    accounting_Template: '',
    account_Type_Id: null,
    deposit_Type: null,
    fund: '',
    grant_Id: '',
    id: null,
    lock_Ach: false,
    lock_CC: false,
    merchant_Id: null,
    org: '',
    project: '',
    service_Fee: false,
    serial: null,
    source: null,
    terminal_Name: '',
    tid: '',
  };

  constructor(
    public dialogRef: MatDialogRef<TerminalComponent>,
    private terminalService: TerminalService,
    private dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public merchantId: number | null
  ) {
    if (merchantId) {
      this.terminal_model.merchant_Id = merchantId;
    }
  }

  // Getters and setters using lodash's _.get and _.set
  get activity(): string | undefined | null {
    return _.get(this.terminal_model, 'activity');
  }
  set activity(value: string | undefined | null) {
    _.set(this.terminal_model, 'activity', value);
  }

  public get accounting_Template(): string | undefined | null {
    return this.terminal_model.accounting_Template;
  }
  public set accounting_Template(value: string | undefined | null) {
    this.terminal_model.accounting_Template = value;
  }

  public get account_Type_Id(): number | undefined | null {
    return this.terminal_model.account_Type_Id;
  }
  public set account_Type_Id(value: number | undefined | null) {
    this.terminal_model.account_Type_Id = value;
  }

  public get deposit_Type(): boolean | undefined | null {
    return this.terminal_model.deposit_Type;
  }
  public set deposit_Type(value: boolean | undefined | null) {
    this.terminal_model.deposit_Type = value;
  }

  public get fund(): string | undefined | null {
    return this.terminal_model.fund;
  }
  public set fund(value: string | undefined | null) {
    this.terminal_model.fund = value;
  }

  public get grant_Id(): string | undefined | null {
    return this.terminal_model.grant_Id;
  }
  public set grant_Id(value: string | undefined | null) {
    this.terminal_model.grant_Id = value;
  }

  public get lock_Ach(): boolean | undefined | null {
    return this.terminal_model.lock_Ach;
  }
  public set lock_Ach(value: boolean | undefined | null) {
    this.terminal_model.lock_Ach = value;
  }

  public get lock_CC(): boolean | undefined | null {
    return this.terminal_model.lock_CC;
  }
  public set lock_CC(value: boolean | undefined | null) {
    this.terminal_model.lock_CC = value;
  }

  public get org(): string | undefined | null {
    return this.terminal_model.org;
  }
  public set org(value: string | undefined | null) {
    this.terminal_model.org = value;
  }

  public get project(): string | undefined | null {
    return this.terminal_model.project;
  }
  public set project(value: string | undefined | null) {
    this.terminal_model.project = value;
  }

  public get service_Fee(): boolean | undefined | null {
    return this.terminal_model.service_Fee;
  }
  public set service_Fee(value: boolean | undefined | null) {
    this.terminal_model.service_Fee = value;
  }

  public get serial(): string | undefined | null {
    return this.terminal_model.serial;
  }
  public set serial(value: string | undefined | null) {
    this.terminal_model.serial = value;
  }

  public get source(): string | undefined | null {
    return this.terminal_model.source;
  }
  public set source(value: string | undefined | null) {
    this.terminal_model.source = value;
  }

  public get terminal_Name(): string | undefined | null {
    return this.terminal_model.terminal_Name;
  }
  public set terminal_Name(value: string | undefined | null) {
    this.terminal_model.terminal_Name = value;
  }

  public get tid(): string | undefined | null {
    return this.terminal_model.tid;
  }
  public set tid(value: string | undefined | null) {
    this.terminal_model.tid = value;
  }

  public get merchant_Id(): number | undefined | null {
    return this.terminal_model.merchant_Id;
  }
  public set merchant_Id(value: number | undefined | null) {
    this.terminal_model.merchant_Id = value;
  }

  // Getter for action (determines whether it's an add or edit action)
  get action() {
    return this.id ? "Edit" : "Add";
  }

  // Get terminal id
  get id(): number | undefined | null {
    return _.get(this.terminal_model, 'id');
  }

  // Getters and setters for updateTID
  get updateTID(): boolean {
    return this._updateTID;
  }
  set updateTID(value: boolean) {
    this._updateTID = value;
  }

  // Load terminal data by ID
  public loadData(terminal_Id: number) {
    this.terminalService.by_Id(terminal_Id).subscribe((result) => {
      _.assign(this.terminal_model, result); // Merge result into terminal_model using lodash's _.assign
    });
  }

  // Save terminal data
  public onSaveClick() {
    if (this.terminal_model) {
      const clonedTerminal = _.cloneDeep(this.terminal_model); // Deep clone using lodash's _.cloneDeep

      this.existingTid().subscribe((results) => {
        if (!results) {
          if (this.updateTID) {
            _.set(clonedTerminal, 'tid', null); // Modify the cloned object's tid property using _.set
          }
          this.terminalService.save(clonedTerminal).subscribe((results) => {
            if (results.valid) {
              _.assign(this.terminal_model, results.object); // Merge result into terminal_model using lodash's _.assign
              this.dialogRef.close();
            }
          });
        }
      });

    }
  }

  // Handle close button click
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Check for existing TID
  public checkForExistsingTid = () => {
    this.existingTid().subscribe(() => { });
  }

  // Check for existing TID
  public existingTid = (): Observable<boolean> => {
    const tid = _.get(this.terminal_model, 'tid');
    if (tid) {
      return this.terminalService.by_Tid(tid).pipe(
        switchMap((results) => {
          if (results != null) {
            const current = results.id == this.id;
            if (!current) {
              const dialogRef = this.dialog.open(PopupMessageComponent, {
                data: {
                  title: 'TID Exists',
                  message: 'The TID:' + tid + ' already exists.'
                }
              });
              return of(true); // Emit true when the popup is displayed
            }
          }
          return of(false); // Emit false when no popup is displayed
        }),
        catchError((error) => {
          console.error('Error checking for existing TID:', error);
          return of(false); // Handle errors and emit false
        })
      );
    }

    return of(false); // If tid is not truthy, emit false immediately
  }
}
