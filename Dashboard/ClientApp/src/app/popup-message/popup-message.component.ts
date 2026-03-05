import { Component, Inject, AfterViewInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';

@Component({
    selector: 'app-popup-message',
    imports: [CommonModule, MatDialogModule],
    templateUrl: './popup-message.component.html',
    styleUrls: ['./popup-message.component.scss']
})
export class PopupMessageComponent implements AfterViewInit {
  @ViewChild('htmlContainer') htmlContainer: ElementRef | null | undefined = null;
  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { title: string, message: string, html: string }
  ) { }

  ngAfterViewInit() {
    // After the view is initialized, render HTML content and initialize Bootstrap components
    this.renderHtmlContent();
  }

  private renderHtmlContent() {
    // Check if HTML content is provided
    if (this.data && this.data.html && this.htmlContainer) {
      // Render HTML content into the container
      this.htmlContainer.nativeElement.innerHTML = this.data.html;
    }
  }

  // Title of the dialog
  get title(): string {
    return this.data.title;
  }

  // Message to display in the dialog
  get message(): string | null {
    return this.data.message;
  }

  // Message to display in the dialog
  get html(): string | null {
    return this.data.html;
  }

  onCloseClick(): void {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }
}
