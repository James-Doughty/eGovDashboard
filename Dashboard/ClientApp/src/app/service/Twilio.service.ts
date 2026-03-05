import { Injectable, NgModule } from "@angular/core";
import { Twilio_WebApi } from "../WebApi/Base/Twilio_WebApi";
import { AuthService } from "./Auth.service";
import { GoogleRecaptchaService } from "./GoogleRecaptcha";
import { switchMap } from "rxjs";

@NgModule({
  providers: [Twilio_WebApi]
})
export class TwilioService {
  constructor(
    private twilio_WebApi: Twilio_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService) {
  }

  sendVerificationCode(to?: string, channel?: string) {
    // Reset access token and reCAPTCHA token
    //this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    // Execute reCAPTCHA and proceed with login validation
    return this.googleRecaptchaService.execute('forms_login').pipe(
      switchMap((value: string) => {
        // Store reCAPTCHA token
        this.authService.googleReCaptchaToken = value;

        return this.twilio_WebApi.SendVerificationCode(to, channel);
      })
    );
  }

  verifyCode(to?: string, code?: string, sid?: string) {
    // Reset access token and reCAPTCHA token
    //this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    // Execute reCAPTCHA and proceed with login validation
    return this.googleRecaptchaService.execute('forms_login').pipe(
      switchMap((value: string) => {
        // Store reCAPTCHA token
        this.authService.googleReCaptchaToken = value;

        return this.twilio_WebApi.VerifyCode(to, code, sid);
      })
    );
  }
}
