import { Component, ElementRef, Inject, Optional, ViewChild } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { AuthService } from '../../service/Auth.service';
import { ActivatedRoute } from '@angular/router';
import { ConfigurationService } from '../../service/Configuration.service';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

@Component({
    selector: 'reportviewer',
    imports: [ConfigurationService, MatIconModule, MatDialogModule],
    templateUrl: './reportviewer.component.html',
    styleUrls: ['./reportviewer.component.scss']
})
export class ReportviewerComponent {
  @ViewChild('reportServerIframe') iframe: ElementRef | null = null;
  reportPath: string | null = null;
  source: SafeResourceUrl | null = null;
  posted: boolean = false;
  reportViewer: string | undefined | null = null;

  constructor(
    private sanitizer: DomSanitizer,
    private authService: AuthService,
    private route: ActivatedRoute,
    private configurationService: ConfigurationService,
    @Optional() public dialogRef?: MatDialogRef<ReportviewerComponent>,
    @Optional() @Inject(MAT_DIALOG_DATA) private data?: {
      system: string,
      folder: string,
      report: string,
      parameters: string
    }
  ) {
    console.log('data', data);
  }

  ngOnInit() {
    // Fetch the report viewer URL from the configuration service
    this.configurationService.getReportViewer().subscribe((result) => {
      this.reportViewer = result.value;

      if (this.reportViewer) {
        // Set the source for the iframe with a safe URL
        this.source = this.sanitizer.bypassSecurityTrustResourceUrl(this.reportViewer);
      }
    });
    console.log('ngOnInit');
    window.addEventListener('message', this.onMessageFromIframe.bind(this));
  }

  onMessageFromIframe(event: MessageEvent) {
    console.log('child message', event.data);
    if (event.data?.type === 'iframe-ready') {
      this.sendCredentials();
    }
  }

  public sendCredentials() {
    console.log('sendCredentials', this.route);

    // Extract parameters from the current route
    this.route.params.subscribe(params => {
      console.log('params', params);
      if (Object.keys(params).length > 0) {
        // Access the parameters and construct the report path
        const system = params['system'];
        const folder = params['folder'];
        const report = params['report'];
        const parameters = params['parameter'];

        if (system && folder && report) {
          this.sendReportCredentials(system, folder, report, parameters);
        }
      }
    });

    // If data is provided via MAT_DIALOG_DATA, use it to send report credentials
    if (this.data) {
      if (this.data.system && this.data.folder && this.data.report) {
        this.sendReportCredentials(this.data.system, this.data.folder, this.data.report, this.data.parameters);
      }
    }
  }

  public sendReportCredentials(system: string, folder: string, report: string, parameters: string) {
    console.log('iframe');
    if (this.iframe) {
      // Check if the report path is already posted
      this.posted = this.reportPath === `/${system}/${folder}/${report}`;

      console.log('posted', this.posted, this.reportPath, `/${system}/${folder}/${report}`);

      // Construct the report path
      this.reportPath = `/${system}/${folder}/${report}`;

      console.log('sendCredentials', this.iframe, this.reportPath, this.authService.access_token, this.posted);
      console.log('report viewer check', this.iframe, this.reportPath, this.authService.access_token, this.posted)
      // Send the credentials to the iframe if the report is not already posted
      if (this.iframe && this.reportPath && this.authService.access_token && !this.posted) {
        // Data to send to the iframe
        const dataToSend = { token: this.authService.access_token, path: this.reportPath, parameters: parameters };

        // Access the iframe element and send a message
        const iframeElement: HTMLIFrameElement = this.iframe.nativeElement;
        console.log('iframeElement', iframeElement.contentWindow, this.reportViewer);
        if (iframeElement.contentWindow && this.reportViewer) {

          iframeElement.contentWindow.postMessage(JSON.stringify(dataToSend), this.reportViewer);
          this.posted = true;
        }
      }
    }
  }

  // Close the dialog
  close = () => {
    console.log('close');
    if (this.dialogRef) {
      this.dialogRef.close();
    }
  }
}


/*
import { Component, ElementRef, Inject, Optional, ViewChild } from '@angular/core';

import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { AuthService } from '../../service/Auth.service';
import { ActivatedRoute } from '@angular/router';
import { ConfigurationService } from '../../service/Configuration.service';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'reportviewer',
  standalone: true,
  imports: [ConfigurationService, MatIconModule],
  templateUrl: './reportviewer.component.html',
  styleUrls: ['./reportviewer.component.scss']
})
export class ReportviewerComponent {
  @ViewChild('reportServerIframe') iframe: ElementRef | null = null;
  reportPath: string | null = null;
  source: SafeResourceUrl | null = null;
  posted: boolean = false;
  reportViewer: string | undefined | null = null;

  constructor(private sanitizer: DomSanitizer,
    private authService: AuthService, private route: ActivatedRoute,
    private configurationService: ConfigurationService,
    @Optional() public dialogRef: MatDialogRef<ReportviewerComponent>,
    @Optional() @Inject(MAT_DIALOG_DATA) private data?: {
      system: string,
      folder: string,
      report: string,
      parameters: string
    }) {
    console.log('data',data);
  }

  ngOnInit() {
    this.configurationService.getReportViewer().subscribe((result) => {
      this.reportViewer = result.value

      if (this.reportViewer) {
        this.source = this.sanitizer
          .bypassSecurityTrustResourceUrl(this.reportViewer);
      }
    });
    console.log('ngOnInit');
  }

  public sendCredentials() {
    console.log('sendCredentials', this.route);
    // Extract parameters from the current route
    this.route.params.subscribe(params => {
      console.log('params', params);
      if (Object.keys(params).length > 0) {
        // Access the parameters and construct the report path
        const system = params['system'];
        const folder = params['folder'];
        const report = params['report'];
        const parameters = params['parameter'];

        if (system && folder && report) {
          this.sendReportCredentials(system, folder, report, parameters);
        }
      }
    });
    if (this.data) {
      if (this.data.system && this.data.folder && this.data.report) {
        this.sendReportCredentials(this.data.system, this.data.folder, this.data.report, this.data.parameters);
      }
    }
  }

  public sendReportCredentials(system: string, folder: string, report: string, parameters: string) {

    this.posted = this.reportPath == `/${system}/${folder}/${report}`;

    console.log('posted', this.posted, this.reportPath, `/${system}/${folder}/${report}`);

    // Construct the report path
    this.reportPath = `/${system}/${folder}/${report}`;

    console.log('sendCredentials', this.iframe, this.reportPath, this.authService.access_token, this.posted);

    if (this.iframe && this.reportPath && this.authService.access_token && !this.posted) {
      // Example data to send to the iframe
      const dataToSend = { token: this.authService.access_token, path: this.reportPath, parameters: parameters};

      // Access the iframe element and send a message
      const iframeElement: HTMLIFrameElement = this.iframe.nativeElement;
      console.log(iframeElement.contentWindow);
      if (iframeElement.contentWindow && this.reportViewer) {
        console.log('posting', dataToSend);
        iframeElement.contentWindow.postMessage(JSON.stringify(dataToSend), this.reportViewer);
        this.posted = true;
      }
    }
  }

  close = () => {
    console.log('close');
    this.dialogRef.close();
  }
}
*/
