import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GridModule } from '@progress/kendo-angular-grid';
import { ProfileService } from '../../../service/Profile.service';
import { Grid_Profile_Model } from '../../../Model/Base/Grid_Profile_Model';
import { Router } from '@angular/router';
import { Buffer } from 'buffer';
import { CardCaptureComponent } from './profile/card-capture/card-capture.component';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { Action_Result_Model } from '../../../Model/Base/Action_Result_Model';
import { ProfileMerchantComponent } from './profile/profile-merchant/profile-merchant.component';
import { finalize, tap } from 'rxjs';
import { Profile_Details_Model } from '../../../Model/Base/Profile_Details_Model';
import { Merchant_Model } from '../../../Model/Base/Merchant_Model';
import * as _ from 'lodash-es';
import { Profile_Request_Model } from '../../../Model/Base/Profile_Request_Model';

@Component({
    selector: 'profiles',
    imports: [CommonModule, FormsModule, GridModule, CardCaptureComponent, MatIconModule],
    providers: [ProfileService],
    templateUrl: './profiles.component.html',
    styleUrl: './profiles.component.scss'
})
export class ProfilesComponent {
  private _firstName: string | undefined = undefined;
  private _lastName: string  | undefined = undefined;
  private _profileId: string | undefined = undefined;

  loading: boolean = false;
  initLoading: boolean = false;
  get firstName(): string | undefined {
    return this._firstName;
  }

  set firstName(value: string | undefined) {
    this._firstName = value;
    this.loadGrid();
  }

  get lastName(): string | undefined {
    return this._lastName;
  }

  set lastName(value: string | undefined) {
    this._lastName = value;
    this.loadGrid();
  }

  get profileId(): string | undefined {
    return this._profileId;
  }

  set profileId(value: string | undefined) {
    this._profileId = value;
    this.loadGrid();
  }

  data: Array<Grid_Profile_Model> = [];

  constructor(private dialog: MatDialog,
    private profileService: ProfileService,
    private router: Router) {

  }

  ngOnInit() {
    this.initLoading = true;
    this.loadGrid();
  }

  private loadGrid() {
    this.loading = true;
    this.profileService.Search(this._firstName, this._lastName, this._profileId).subscribe((results) => {
      this.data = results;
      this.loading = false;
      this.initLoading = false;
    });
  }

  public showEditProfile(profileId: string) {    
    this.router.navigate(['/profile', Buffer.from(profileId.toString()).toString('base64'),'profiles']);
  }

  public showAddProfile() {
    this.addMerchant();
    //const dialogRef = this.dialog.open(CardCaptureComponent);
    //dialogRef.afterClosed().subscribe((results: Action_Result_Model) => {
    //  console.log('profile', results);
    //  if (results.valid) {
    //    this.addMerchant();
    //  }
    //  this.loadGrid();
    //});
  }

  public addMerchant() {
    var merchants: Array<Merchant_Model> = [];
    const dialogRef = this.dialog.open(ProfileMerchantComponent, {
      data: {
        profileId: this._profileId,
        merchants: merchants
      }
    });
    dialogRef.afterClosed().subscribe((results) => {
      console.log('results', results);
      if (results) {
        if (results.merchants) {
          if (results.merchants.length > 0) {
            const merchants = results.merchants;
            const dialogRef = this.dialog.open(CardCaptureComponent);
            dialogRef.afterClosed().subscribe((results: Action_Result_Model) => {
              console.log('profile', results);
              if (results.valid) {
                this.loadProfile(results.object, merchants);
              }
              else {
                this.loadGrid();
              }
            });
          }
        }
      }
    });
  }

  private loadProfile(profileId: string,merchants: Array<Merchant_Model>) {
    this.profileService.By_Profile_Id(profileId).pipe(
      tap(results => {
        _.forEach(results, (m) => {
          m.merchant_Access = merchants;
          this.update(m);
        });        
      })
    ).subscribe();
  }

  public update(profile: Profile_Details_Model) {
    const merchants = profile.merchant_Access?.map(m => ({ mid: m.mid }));

    const profile_Request: Profile_Request_Model = {
      card: profile.card,
      customer: profile.customer,
      profile_Merchant_Terminal: merchants,
      account_Id: profile.account_Id,
      profile_Id: profile.profileId,
      iotp_Trans_Id: null,
      default_Account: profile.default_Account,
      returns: null
    };

    this.profileService.Store(profile_Request).pipe(
      tap(results => {
        this.loadGrid();
      })
    ).subscribe({
      complete: () => {
      }
    });
  }

}
