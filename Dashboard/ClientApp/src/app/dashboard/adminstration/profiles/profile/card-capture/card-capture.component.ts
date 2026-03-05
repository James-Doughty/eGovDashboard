import { ChangeDetectorRef, Component, EventEmitter, HostListener, Inject, Input, Output } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { ProfileService } from '../../../../../service/Profile.service';
import { ActivatedRoute } from '@angular/router';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Terminal_Model } from '../../../../../Model/Base/Terminal_Model';
import { Profile_Merchant_Model } from '../../../../../Model/Base/Profile_Merchant_Model';
import { map, tap } from 'rxjs';
import { ProfileMerchantComponent } from '../profile-merchant/profile-merchant.component';
import { Profile_Details_Merchant_Model } from '../../../../../Model/Base/Profile_Details_Merchant_Model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Profile_Payment_Merchant_Terminal_Model } from '../../../../../Model/Base/Profile_Payment_Merchant_Terminal_Model';

@Component({
    selector: 'card-capture',
    imports: [ProfileMerchantComponent, CommonModule, FormsModule],
    providers: [ProfileService],
    templateUrl: './card-capture.component.html',
    styleUrl: './card-capture.component.scss'
})
export class CardCaptureComponent {
  private iframeUrl: any | undefined = null;
  private _iframe: string | undefined = undefined;
  private id: string | undefined = undefined;

  @HostListener('window:message', ['$event'])
  onMessage(event: MessageEvent) {
    // Check if the message is sent from the iframe
    if (event.origin !== window.location.origin || !event.data.ePayId) {
      return;
    }

    if (event.data.ePayId) {
      // Retrieve the ID from the message
      const idFromIframe = event.data.ePayId;

      // Handle the received ID
      this.id = idFromIframe;
      console.log(this.id);
      if (this.id === 'cancel') {
        this.dialogRef.close();
      }
      else {
        this.process_profile(this.id);
      }
    }
    // You can perform further actions with the received ID here
  }


  //Get the iframe
  get iframeURL() {
    return this.iframeUrl;
  }


  get iframe() {
    return this._iframe;
  }
  set iframe(value: string | undefined) {
    this._iframe = value;
  }

  constructor(
    private cdRef: ChangeDetectorRef,
    @Inject(MAT_DIALOG_DATA) public data: {
      profileId: string | undefined,
      merchants_Terminals: Array<Profile_Payment_Merchant_Terminal_Model>,
    },
    private sanitizer: DomSanitizer,
    private profileService: ProfileService,
    public dialogRef: MatDialogRef<CardCaptureComponent>
  ) {
  }

  //Get the iframe url
  ngOnInit() {
    this.generateIframe();
  }

  private generateIframe() {
    this.profileService.Generate_ePay_Link(
      this.getBaseUrl() + '/card-captured',
      this.getBaseUrl() + '/card-captured?ID=cancel',
      this.data?.profileId,
      this.data?.merchants_Terminals
    ).pipe(
      tap(results => {
        if (results && results.valid) {
          this._iframe = results.object;
          if (this._iframe) {
            this.iframeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(this._iframe);
          }
        }
      }),
      map(results => results) // Optionally, you can map the results if needed
    ).subscribe();
  }

  getBaseUrl(): string {
    const protocol = window.location.protocol;
    const host = window.location.host;
    return `${protocol}//${host}/`;
  }

  private process_profile(id?: string) {
    this.profileService.Process_Profile(id).subscribe((results) => {
      this.dialogRef.close(results);
    });
  }
}

