/*
TESTED 6/11/2024
*/
import { Component, ElementRef, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { Google_Configuration_Service } from '../../service/Google_Configuration_Service';
import { DomSanitizer } from '@angular/platform-browser';

declare const google: any;

@Component({
  standalone: true,
  selector: 'google-sign-in',
  templateUrl: './googlesignin.component.html',
  styleUrls: ['./googlesignin.component.scss']
})
export class GoogleSignInComponent {
  @ViewChild('gbutton', { static: true }) gbutton: ElementRef = new ElementRef({});
  @Output() credentialResponse = new EventEmitter<any>();

  constructor(private google_Configuration_Service: Google_Configuration_Service,
    public sanitizer: DomSanitizer) {
  }

  ngOnInit() {
    this.google_Configuration_Service.loadGoogleConfiguration().subscribe();
  }

  ngAfterViewInit(): void {
    this.google_Configuration_Service.googleConfiguration$.subscribe((results) => {
      if (results) {
        google.accounts.id.initialize({
          client_id: results.client_id,
          callback: this.handleCredentialResponse.bind(this)
        });
        google.accounts.id.renderButton(
          this.gbutton.nativeElement,
          { theme: 'outline', size: 'large' } // customization attributes
        );
        google.accounts.id.prompt(); // also display the One Tap dialog
      }
    });
  }

  handleCredentialResponse(account: any) {
    this.credentialResponse.emit(account);
  }
}
