import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogActions, MatDialogContent, MatDialogRef, MatDialogTitle } from '@angular/material/dialog';
import { Profile_Details_Model } from '../../../../../Model/Base/Profile_Details_Model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProfilePaymentMerchantTerminalComponent } from './profile-payment-merchant-terminal/profile-payment-merchant-terminal.component';
import { Terminal_Model } from '../../../../../Model/Base/Terminal_Model';
import { InputsModule } from '@progress/kendo-angular-inputs';
import * as _ from 'lodash-es';
import { CardCaptureComponent } from '../card-capture/card-capture.component';
import { ProfileService } from '../../../../../service/Profile.service';
import { Profile_Payment_Merchant_Terminal_Model } from '../../../../../Model/Base/Profile_Payment_Merchant_Terminal_Model';
import { Merchant_Model } from '../../../../../Model/Base/Merchant_Model';
import { PopupMessageComponent } from '../../../../../popup-message/popup-message.component';

@Component({
    selector: 'profile-payment',
    providers: [],
    imports: [CommonModule, FormsModule, MatDialogContent, MatDialogTitle, MatDialogActions, PopupMessageComponent,
        ProfilePaymentMerchantTerminalComponent, InputsModule, CardCaptureComponent, ProfileService],
    templateUrl: './profile-payment.component.html',
    styleUrl: './profile-payment.component.scss'
})
export class ProfilePaymentComponent {
  merchant_id: number | null | undefined = null;
  public accounts: Array<Profile_Payment_Merchant_Terminal_Model> = [];
  public iotptransId: string = 'payment'
  public merchant_descriptor: string | null | undefined = null;
  public product_descriptor: string | null | undefined = null;
  public service_fee: boolean = false;
  public phone: string | null | undefined = null;
  public isProcessing: boolean = false;

  get merchant() {
    return this.merchant_id;
  }
  set merchant(value) {
    this.merchant_id = value;
  }

  get merchants() {    
    if (this.data.profile?.merchant_Access) {
      return this.data.profile.merchant_Access
    }
    else {
      return [];
    }
  }

  constructor(
    private dialog: MatDialog,
    public dialogRef: MatDialogRef<ProfilePaymentComponent>,
    private profileService: ProfileService,
    @Inject(MAT_DIALOG_DATA) public data: {
      profile: Profile_Details_Model
    }) {
  }

  ngOnInit() {
    this.accounts.push({
      amount: null,
      mid: null,
      tid: null
    });
  }

  setTerminal(account: Profile_Payment_Merchant_Terminal_Model | null | undefined, event: Terminal_Model | null | undefined) {
    if (account && event) {
      account.tid = event.tid;
    }
  }

  setMerchant(account: Profile_Payment_Merchant_Terminal_Model | null | undefined, event: Merchant_Model | null | undefined) {
    if (account && event) {
      account.mid = event.mid;
    }
  }

  addLineItem() {
    this.accounts.push({
      amount: null,
      mid: null,
      tid: null
    });
  }

  isValid() {
    return !(_.find(this.accounts, (a: Profile_Payment_Merchant_Terminal_Model) => {
      return a.amount === null || a.mid == null || a.mid === null || a.tid === null || a.tid === null
    }));
  }

  makePayment() {
    this.isProcessing = true;
    this.profileService.Make_Payment({
      profile_Id: this.data.profile.profileId,
      merchant_Terminals: this.accounts,
      account_Id: this.data.profile.account_Id,
      iotp_Trans_Id: this.iotptransId,
      merchant_Descriptor: this.merchant_descriptor,
      product_Descriptor: this.product_descriptor,
      service_Fee: this.service_fee,
      phone : this.phone
    }).subscribe((results) => {
      this.isProcessing = false;
      if (results.valid) {
        this.openPopup('Payment', 'The payment was successful').afterClosed().subscribe((r) => {
          this.dialogRef.close();
        });
      }
      else {
        this.openPopup('Payment', 'The payment failed.' + results.message)
      }
    });
  }

  // Helper function to open popup message
  private openPopup(title: string, message: string) {
    return this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

}
