import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { MatDialog, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Merchant_Model } from '../../../../Model/Base/Merchant_Model';
import { MerchantService } from '../../../../service/Merchant.service';
import { catchError, Observable, of, switchMap } from 'rxjs';
import * as _ from 'lodash-es'; // Import lodash library

@Component({
    selector: 'merchant',
    imports: [CommonModule, FormsModule, InputsModule, MerchantService, PopupMessageComponent],
    providers: [],
    templateUrl: './merchant.component.html',
    styleUrls: ['./merchant.component.scss']
})
export class MerchantComponent {
  public updateMID: boolean = false;
  private _merchat_details: Merchant_Model = {
    id: null,
    merchant_Name: "",
    short_Name: "",
    mid: "",
    other_Number: "",
    state_Orginization: "",
    address: "",
    address2: "",
    city: "",
    state: "WV",
    zip:""
  };

  get action() {
    return this.id ? "Edit" : "Add";
  }

  get MID() {
    return this._merchat_details.mid;
  }
  set MID(value) {
    this._merchat_details.mid = value;
  }

  get merchant_Name() {
    return this._merchat_details.merchant_Name;
  }
  set merchant_Name(value) {
    this._merchat_details.merchant_Name = value;
  }

  get shortName() {
    return this._merchat_details.short_Name;
  }
  set shortName(value) {
    this._merchat_details.short_Name = value;
  }

  get stateOrg() {
    return this._merchat_details.state_Orginization;
  }
  set stateOrg(value) {
    this._merchat_details.state_Orginization = value;
  }

  get otherNumber() {
    return this._merchat_details.other_Number;
  }
  set otherNumber(value) {
    this._merchat_details.other_Number = value;
  }

  get address() {
    return this._merchat_details.address;
  }
  set address(value) {
    this._merchat_details.address = value;
  }

  get address2() {
    return this._merchat_details.address2;
  }
  set address2(value) {
    this._merchat_details.address2 = value;
  }

  get city() {
    return this._merchat_details.city;
  }
  set city(value) {
    this._merchat_details.city = value;
  }

  get state() {
    return this._merchat_details.state;
  }
  set state(value) {
    this._merchat_details.state = value;
  }

  get zip() {
    return this._merchat_details.zip;
  }
  set zip(value) {
    this._merchat_details.zip = value;
  }

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public id: number | null,
    private merchantService: MerchantService,
    private dialog: MatDialog
  ) {
  }

  public loadData(id: number) {
    this.id = id;
    return this.merchantService.by_Id(id).subscribe((results) => {
      this._merchat_details = results;
    });
  }

  public onSaveClick() {
    if (this._merchat_details) {
      // Clone the _merchat_details object
      const clonedDetails = { ...this._merchat_details } as Merchant_Model;

      this.existingMid().subscribe((results) => {
        if (!results) {
          if (this.updateMID) {
            // Modify the cloned object's mid property
            clonedDetails.mid = null;
          }
          this.merchantService.save(clonedDetails).subscribe((results) => {
            if (results.valid) {
              this._merchat_details = results.object;
              // Close the dialog when the user clicks the close button
              this.dialogRef.close();
              this.processingEvent.emit(true);
            }
          }
          );
        }
      });
    }
  }

  onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  public checkForExistsingMid = () => {
    this.existingMid().subscribe(() => { });
  }

  public existingMid = (): Observable<boolean> => {
    if (this.MID) {
      return this.merchantService.by_Mid(this.MID).pipe(
        switchMap((results) => {
          if (results != null) {
            const current = results.id == this.id;
            if (!current) {
              const dialogRef = this.dialog.open(PopupMessageComponent, {
                data: {
                  title: 'MID Exists',
                  message: 'The MID:' + this.MID + ' already exists.'
                }
              });
              return of(true); // Emit true when the popup is displayed
            }
          }
          return of(false); // Emit false when no popup is displayed
        }),
        catchError((error) => {
          console.error('Error checking for existing MID:', error);
          return of(false); // Handle errors and emit false
        })
      );
    }

    return of(false); // If this.MID is not truthy, emit false immediately
  }

}
