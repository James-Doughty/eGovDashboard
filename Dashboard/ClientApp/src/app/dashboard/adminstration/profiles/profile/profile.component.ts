import { Component } from '@angular/core';
import { ProfileService } from '../../../../service/Profile.service';
import { Profile_Details_Model } from '../../../../Model/Base/Profile_Details_Model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Buffer } from 'buffer';
import { CountryComponent } from '../../../../country/country.component';
import { Profile_Request_Model } from '../../../../Model/Base/Profile_Request_Model';
import { Profile_Returns_Model } from '../../../../Model/Base/Profile_Returns_Model';
import { CardCaptureComponent } from './card-capture/card-capture.component';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import * as _ from 'lodash-es';
import { MonthComponent } from '../../../../month/month.component';
import { ProfileMerchantComponent } from './profile-merchant/profile-merchant.component';
import { ConfirmationDialogComponent } from '../../../../confirmation-dialog/confirmation-dialog.component';
import { ProfilePaymentComponent } from './profile-payment/profile-payment.component';
import { finalize, switchMap, tap } from 'rxjs';

@Component({
    selector: 'profile',
    imports: [CommonModule, FormsModule, ProfileService, CountryComponent, CardCaptureComponent, MatIconModule,
        MonthComponent, ProfileMerchantComponent, ConfirmationDialogComponent, ProfilePaymentComponent],
    providers: [],
    templateUrl: './profile.component.html',
    styleUrl: './profile.component.scss'
})
export class ProfileComponent {
  public profile_Details: Array<Profile_Details_Model> = [];
  public profile_Details_Clone: Array<Profile_Details_Model> = [];
  public profile_Index: number = 0;
  public isLoading: boolean = false;
  public isSaving: boolean = false;
  private _profileId: string | undefined = undefined;
  public years: Array<number> = [];
  public return_page: string | null | undefined = undefined;

  get profileId() {
    return this.profile_Details[this.profile_Index]?.profileId ?? null;
  }

  get merchants() {
    var m = _.uniqBy(
      _.flatMap(this.profile_Details, 'merchant_Access'),
      'id'
    );
    if (this.profile_Details) {
      return _.uniqBy(
        _.flatMap(this.profile_Details, 'merchant_Access'),
        'id'
      );
    }
    else {
      return null;
    }
    return null;
  }

  get cardHolder() {
    return this.profile_Details[this.profile_Index]?.card?.card_Holder_Name;
  }
  set cardHolder(value: string | null | undefined) {
    var card = this.profile_Details[this.profile_Index]?.card;
    if (card) {
      card.card_Holder_Name = value;
    }
  }

  get firstName() {
    return this.profile_Details[this.profile_Index]?.customer?.first_Name;
  }
  set firstName(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.first_Name = value;
    }
  }

  get lastName() {
    return this.profile_Details[this.profile_Index]?.customer?.last_Name;
  }
  set lastName(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index].customer;
    if (customer) {
      customer.last_Name = value;
    }
  }

  get billingAddress() {
    return this.profile_Details[this.profile_Index]?.customer?.address_1;
  }
  set billingAddress(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.address_1 = value;
    }
  }

  get billingAddress2() {
    return this.profile_Details[this.profile_Index]?.customer?.address_2;
  }
  set billingAddress2(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.address_2 = value;
    }
  }

  get billingCity() {
    return this.profile_Details[this.profile_Index]?.customer?.city;
  }
  set billingCity(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.city = value;
    }
  }

  get billingState() {
    return this.profile_Details[this.profile_Index]?.customer?.state;
  }
  set billingState(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.state = value;
    }
  }

  get billingZip() {
    return this.profile_Details[this.profile_Index]?.customer?.zip;
  }
  set billingZip(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.zip = value;
    }
  }

  get billingCountry() {
    return this.profile_Details[this.profile_Index]?.customer?.iotp_Country_Id;
  }
  set billingCountry(value: number | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.iotp_Country_Id = value;
    }
  }

  get billingEmail() {
    return this.profile_Details[this.profile_Index]?.customer?.email;
  }
  set billingEmail(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index]?.customer;
    if (customer) {
      customer.email = value;
    }
  }

  get billingPhone() {
    this.profile_Details[this.profile_Index]?.customer?.first_Name
    return this.profile_Details[this.profile_Index]?.customer?.phone;
  }
  set billingPhone(value: string | null | undefined) {
    var customer = this.profile_Details[this.profile_Index].customer;
    if (customer) {
      customer.phone = value;
    }
  }

  get token() {
    return this.profile_Details[this.profile_Index]?.card?.token;
  }

  get expirationMonth() {
    var exp = this.profile_Details[this.profile_Index]?.card?.expiration;
    if (exp) {
      return exp.getMonth() + 1;
    }
    else {
      return 1;
    }
  }
  set expirationMonth(value: number | null | undefined) {
    var exp = this.profile_Details[this.profile_Index].card?.expiration;
    if (exp && value) {
      this.profile_Details[this.profile_Index]?.card?.expiration?.setMonth(value - 1);
    }
    else {
      this.profile_Details[this.profile_Index]?.card?.expiration?.setMonth(0);
    }
  }

  get expirationYear() {
    var exp = this.profile_Details[this.profile_Index]?.card?.expiration;
    if (exp) {
      return exp.getFullYear();
    }
    else {
      return 1;
    }
  }
  set expirationYear(value: number | null | undefined) {
    var exp = this.profile_Details[this.profile_Index].card?.expiration;
    if (exp && value) {
      this.profile_Details[this.profile_Index]?.card?.expiration?.setFullYear(value);
    }
    else {
      this.profile_Details[this.profile_Index]?.card?.expiration?.setMonth((new Date()).getFullYear());
    }
  }

  public cards() {
    const filteredCards = _.compact(_.map(this.profile_Details, 'card'));

    console.log('card', filteredCards);

    return filteredCards;
  }


  public css(profile: Profile_Details_Model) {
    const brandMapping: Record<string, string> = {
      "3": "american-express",
      "4": "visa",
      "2": "mastercard",
      "5": "mastercard",
      "6": "discover"
    };

    const brand_Id = profile.card?.token?.[1];
    const brand = brandMapping[brand_Id ?? ""] ?? "";
    return brand + "-logo";
  }

  constructor(private profileService: ProfileService,
    private router: Router,
    private route: ActivatedRoute,
    private dialog: MatDialog) {
  }

  ngOnInit() {
    const currentYear = new Date().getFullYear();
    this.years = Array.from({ length: 20 }, (_, i) => currentYear + i);

    this.route.paramMap.subscribe(params => {
      // Get the 'iotp_Transaction_Id' parameter from the URL
      var _profileId = params.get('id');
      if (_profileId) {
        this._profileId = Buffer.from(_profileId, 'base64').toString('ascii');
      }
      this.return_page = params.get('return_page');
    });

    if (this._profileId) {
      this.loadProfile();
    }
  }

  private loadProfile() {
    this.isLoading = true;
    this.profileService.By_Profile_Id(this._profileId).pipe(
      tap(results => {
        this.profile_Details = results;
        this.closeDetails();
      }),
      finalize(() => {
        this.isLoading = false;
      })
    ).subscribe();
  }

  public add_Card() {
    const dialogRef = this.dialog.open(CardCaptureComponent, { data: { profileId: this._profileId } });

    dialogRef.afterClosed().pipe(
      switchMap(() => this.profileService.By_Profile_Id(this._profileId))
    ).subscribe(results => {
      this.profile_Details = results;
      this.closeDetails();
    });
  }

  public close() {
    this.router.navigate([this.return_page]);
  }

  public update() {
    const profile = this.profile_Details[this.profile_Index];

    const merchants = profile.merchant_Access?.map(m => ({ mid: m.mid }));

    const profile_Request: Profile_Request_Model = {
      card: profile.card,
      customer: profile.customer,
      profile_Merchant_Terminal: merchants,
      account_Id: profile.account_Id,
      profile_Id: profile.profileId,
      iotp_Trans_Id: null,
      default_Account: profile.default_Account,
      returns: Profile_Returns_Model.Profile_Details
    };

    this.isSaving = true;
    this.profileService.Store(profile_Request).pipe(
      tap(results => {
        if (results.valid) {
          const index = _.findIndex(results.object, { account_Id: profile_Request.account_Id });
          if (index >= 0) {
            this.profile_Index = index;
          }
          this.profile_Details = results.object;
          this.closeDetails();
        }
      })
    ).subscribe({
      complete: () => {
        this.isSaving = false;
      }
    });
  }

  private closeDetails() {
    this.profile_Details_Clone = JSON.parse(JSON.stringify(this.profile_Details));
  }

  public setActiveIndex(account_Id: number | null | undefined) {
    if (account_Id) {
      var index = _.findIndex(this.profile_Details, ((p) => p.account_Id === account_Id));
      if (index > -1) {
        this.profile_Index = index;
      }
    }
  }

  public isActiveIndex(account_Id: number | null | undefined) {
    if (account_Id) {
      var index = _.findIndex(this.profile_Details, ((p) => p.account_Id === account_Id));
      if (index > -1) {
         return this.profile_Index === index;
      }
    }
    return false;
  }

  deleteProfile() {
    const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
      data: {
        title: 'Delete Profile',
        message: 'Are you sure want to delete the profile',
        html: null,
        trueButton: 'Confirm',
        falseButton: 'Cancel'
      }
    });

    dialogRef.afterClosed().pipe(
      switchMap(result => {
        if (result) {
          const account_Id = this.profile_Details[this.profile_Index]?.account_Id;
          if (this.profileId && account_Id) {
            this.isSaving = true;
            return this.profileService.UnStore(this.profileId, undefined).pipe(
              tap(results => {
                if (results.valid) {
                  this.close();
                }
              })
            );
          }
        }
        return [];
      }),
      tap({
        complete: () => {
          this.isSaving = false;
        }
      })
    ).subscribe();
  }

  processTransaction() {
    console.log('processTransaction');
    this.dialog.open(ProfilePaymentComponent, {
      data: {
        profile: this.profile_Details[this.profile_Index]
      }
    });
  }

  deleteCard() {
    const account_Id = this.profile_Details[this.profile_Index]?.account_Id;
    if (this.profileId && account_Id) {
      this.isSaving = true;
      this.profileService.UnStore(this.profileId, account_Id).pipe(
        tap(results => {
          if (results.valid) {
            this.profile_Index = 0;
            this.profile_Details = results.object;
            this.closeDetails();
          }
          this.isSaving = false;
        })
      ).subscribe();
    }
  }

  public canDelete() {
    if (this.profile_Details.length === 1) {
      return true;
    }
    return !this.profile_Details[this.profile_Index].default_Account;
  }

  public canMakeActive() {
    if (this.profile_Details.length === 1) {
      return false;
    }
    return !this.profile_Details[this.profile_Index].default_Account;
  }

  public makeDefault() {
    this.profile_Details[this.profile_Index].default_Account = true;
    this.update();
  }

  public addMerchant() {
    const dialogRef = this.dialog.open(ProfileMerchantComponent, {
      data: {
        profileId: this._profileId,
        merchants : this.merchants
      }
    });
    dialogRef.afterClosed().subscribe((results) => {
      if (results) {
        if (results.merchants) {
          _.forEach(this.profile_Details, (pd) => {
            pd.merchant_Access = results.merchants;
          });
          this.closeDetails();
        }
      }
    });
  }
}
