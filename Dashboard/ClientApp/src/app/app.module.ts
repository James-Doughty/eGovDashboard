import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { HTTP_INTERCEPTORS, provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { TokenInterceptor } from './interceptor/TokenInterceptor';
import { MsalModule, MsalInterceptor, MsalService, MSAL_INSTANCE } from '@azure/msal-angular';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { NgxCaptchaModule } from 'ngx-captcha';
import { MenuModule } from '@progress/kendo-angular-menu';
import { DateInputsModule } from '@progress/kendo-angular-dateinputs';
import { RefreshToken_WebApi } from './WebApi/Base/RefreshToken_WebApi';
import { ScrollingModule } from '@angular/cdk/scrolling';
import { GridModule } from '@progress/kendo-angular-grid';
import { TooltipsModule } from '@progress/kendo-angular-tooltip';
import { InactivityLogoutService } from './service/InactivityLogoutService.service';
import { MatDialogModule } from '@angular/material/dialog';
import { UserPayloadService } from './service/UserPayload.service';
import { AuthService } from './service/Auth.service';
import { User_Payload_WebApi } from './WebApi/Base/User_Payload_WebApi';
import { EditorModule } from '@progress/kendo-angular-editor';
import { Transaction_Queue_SignalrService } from './service/Transaction_Queue_Signalr.service';
import { DateInterceptor } from './interceptor/DateInterceptor';
import { Refresh_Token_Service } from './service/Refresh_Token_Service';
import { GoogleRecaptchaService } from './service/GoogleRecaptcha';
import { ScriptService } from './service/Script.service';


@NgModule({ declarations: [
        AppComponent
    ],
    bootstrap: [AppComponent], imports: [BrowserModule,
        AppRoutingModule,
        FormsModule,
        ReactiveFormsModule,
        MsalModule,
        FontAwesomeModule,
        BrowserAnimationsModule,
        NgxCaptchaModule,
        MenuModule,
        DateInputsModule,
        ScrollingModule,
        GridModule,
        TooltipsModule,
        Transaction_Queue_SignalrService,
        EditorModule,
        MatDialogModule], providers: [
        {
            provide: HTTP_INTERCEPTORS,
            useClass: TokenInterceptor,
            multi: true
        },
        {
            provide: HTTP_INTERCEPTORS,
            useClass: MsalInterceptor,
            multi: true,
        },
        {
            provide: HTTP_INTERCEPTORS,
            useClass: DateInterceptor,
            multi: true
        },
        MsalService,
        AuthService,
        Refresh_Token_Service,
        RefreshToken_WebApi,
        InactivityLogoutService,
        UserPayloadService,
        AuthService,
        User_Payload_WebApi,
        GoogleRecaptchaService,
        ScriptService,
        provideHttpClient(withInterceptorsFromDi())
    ] })
export class AppModule { }
