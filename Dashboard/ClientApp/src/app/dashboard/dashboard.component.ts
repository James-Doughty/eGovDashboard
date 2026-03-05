/*
 TESTED 6/27/2024
*/
import { Component, OnDestroy, OnInit, AfterViewChecked } from '@angular/core';
import { UserPayloadService } from '../service/UserPayload.service';
import { MenubarComponent } from './menubar/menubar.component';
import { ActivatedRoute } from '@angular/router';
import { TransactionsComponent } from './transactions/transactions.component';
import { HeaderComponent } from './header/header.component';
import { TransactionComponent } from './transactions/transaction/transaction.component';
import { MerchantTerminalComponent } from './adminstration/merchant-terminal/merchant-terminal.component';
import { UserManagementComponent } from './adminstration/user-management/user-management.component';
import { ReportviewerComponent } from './reportviewer/reportviewer.component';
import { AccountComponent } from './account/account.component';
import { PasswordExpiredComponent } from './password-expired/password-expired.component';
import { SecurityComponent } from './adminstration/security/security.component';
import { PaymentBrandComponent } from './adminstration/payment-brand/payment-brand.component';
import { MassRefundVoidComponent } from './mass-refund-void/mass-refund-void.component';
import { InvoiceComponent } from './adminstration/invoice/invoice/invoice.component';
import { InvoiceSendComponent } from './adminstration/invoice-send/invoice-send.component';
import { InvoiceGroupsComponent } from './adminstration/invoice-group/invoice-groups.component';
import { DashboardSummaryComponent } from './dashboard-summary/dashboard-summary.component';
import { SecurityService } from '../service/Security.service';
import { UserAccess_Payload_Model } from '../Model/Base/UserAccess_Payload_Model';
import { AccountTypeConfigurationComponent } from './adminstration/account-type-configuration/account-type-configuration.component';
import { DevicesComponent } from './adminstration/devices/devices.component';
import { NotificationsComponent } from './adminstration/notifications/notifications.component';
import { ProfilesComponent } from './adminstration/profiles/profiles.component';
import { ProfileComponent } from './adminstration/profiles/profile/profile.component';
import { InactivityLogoutService } from '../service/InactivityLogoutService.service';
import { InactivityComponent } from '../inactivity/inactivity.component';
import { takeUntil, tap } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
    selector: 'app-dashboard',
    imports: [MenubarComponent, HeaderComponent, TransactionsComponent, TransactionComponent,
        MerchantTerminalComponent, UserManagementComponent, ReportviewerComponent, PasswordExpiredComponent,
        AccountComponent, PaymentBrandComponent, SecurityComponent, MassRefundVoidComponent,
        InvoiceComponent, InvoiceSendComponent, InvoiceGroupsComponent, DashboardSummaryComponent,
        SecurityService, AccountTypeConfigurationComponent, DevicesComponent, NotificationsComponent,
        ProfilesComponent, ProfileComponent, InactivityComponent],
    providers: [],
    templateUrl: './dashboard.component.html',
    styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit, OnDestroy, AfterViewChecked {

  public user_payload: UserAccess_Payload_Model | undefined;
  public component: string | undefined;
  public password_expired: boolean | undefined | null = false;
  public loading: boolean = false;
  private destroy$ = new Subject<void>(); // Subject to handle unsubscription

  constructor(
    private userPayloadService: UserPayloadService,
    private route: ActivatedRoute,
    private securityService: SecurityService
  ) { }

  // Lifecycle hook for component initialization
  ngOnInit() {
    this.loadUser(true); // Load user data on component initialization
  }

  // Lifecycle hook for component destruction
  ngOnDestroy() {
    this.destroy$.next(); // Emit a value to signal unsubscription
    this.destroy$.complete(); // Complete the subject to clean up
  }

  // Load user data with optional caching
  private loadUser(allowCached?: boolean) {
    this.loading = true; // Set loading state
    this.userPayloadService.get_User(allowCached).pipe(
      tap((u) => {
        this.user_payload = u; // Assign user payload
        this.password_expired = this.user_payload.password_Expired; // Check if password is expired
        this.loading = false; // Reset loading state
        this.loadComponent(); // Load the component based on route data
      }),
      takeUntil(this.destroy$) // Automatically unsubscribe when component is destroyed
    ).subscribe();
  }

  // Load the component based on route data
  private loadComponent() {
    const routeData = this.route.snapshot.data;
    this.component = routeData.component;
  }

  // Refresh user data if the provided value is true
  public refreshUser(value: boolean | null | undefined) {
    if (value) {
      this.loadUser(false); // Reload user data without caching
    }
  }

  // Lifecycle hook for after the view has been checked
  ngAfterViewChecked() {
    this.securityService.apply(); // Apply security settings
  }
}
