import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ForgotaccountComponent } from './login/forgotaccount/forgotaccount.component';
import { LoginMainComponent } from './login/login.component';
import { NewAccountComponent } from './login/newaccount/newaccount.component';
import { PasswordresetComponent } from './login/passwordreset/passwordreset.component';
import { PasswordResetInvalidateComponent } from './login/passwordresetinvalidate/passwordresetinvalidate.component';
import { LogoutComponent } from './logout/logout.component';
import { CardCapturedComponent } from './dashboard/adminstration/profiles/profile/card-captured/card-captured.component';
import { SignupComponent } from './login/signup/signup.component';
import { auth_Guard } from './auth-guard';

const routes: Routes = [
  { path: "", component: LoginMainComponent },
  { path: "login", component: LoginMainComponent },
  { path: "logout", component: LogoutComponent },
  { path: "newaccount/:id", component: NewAccountComponent },
  { path: "forgotaccount", component: ForgotaccountComponent },
  { path: "signup", component: SignupComponent },  
  { path: "password/reset/:id", component: PasswordresetComponent },
  { path: "password/invalidate/:id", component: PasswordResetInvalidateComponent },
  { path: "dashboard", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "dashboard" } },
  { path: "transactions", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "transactions" } },
  { path: "transaction/:id", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "transaction-details" } },
  { path: "merchant-terminal", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "merchant-terminal" } },
  { path: "user-management", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "user-management" } },
  { path: "account", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "account" } },
  { path: "security", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "security" } },
  { path: "payment-brand", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "payment-brand" } },
  { path: "invoice", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "invoice" } },
  { path: "invoice-send", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "invoice-send" } },
  { path: "invoice-setup", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "invoice-setup" } },
  { path: "account-type-configuration", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "account-type-configuration" } },
  { path: "devices", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "devices" } },
  { path: "notifications", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "notifications" } },
  { path: "profiles", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "profiles" } },
  { path: "profile/:id/:return_page", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "profile" } },
  { path: "card-captured", component: CardCapturedComponent, canActivate: [auth_Guard] },
  { path: "mass-refund-void", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "mass-refund-void" } },
  {
    path: "reports/:system/:folder/:report", component: DashboardComponent, canActivate: [auth_Guard], data: { "component": "reportviewer" },
    runGuardsAndResolvers: 'always'
  },
  { path: '**', redirectTo: '', pathMatch: 'full' } // Wildcard route for undefined paths
];
@NgModule({
  imports: [RouterModule.forRoot(routes, { enableTracing: true, onSameUrlNavigation: 'reload' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
