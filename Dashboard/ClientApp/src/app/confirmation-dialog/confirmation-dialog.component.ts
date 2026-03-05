import { Component, ElementRef, Inject, ViewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

@Component({
    selector: 'confirmation-dialog',
    imports: [MatDialogModule, MatButtonModule],
    templateUrl: './confirmation-dialog.component.html',
    styleUrl: './confirmation-dialog.component.scss'
})
export class ConfirmationDialogComponent {
  @ViewChild('htmlContainer') htmlContainer: ElementRef | null | undefined = null;
  constructor(
    public dialogRef: MatDialogRef<ConfirmationDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: {
      title: string,
      message: string | null,
      html: string | null,
      trueButton: string | null,
      falseButton: string | null
    }
  ) {

  }

  ngAfterViewInit() {
    // After the view is initialized, render HTML content and initialize Bootstrap components
    this.renderHtmlContent();
  }

  private renderHtmlContent = () => {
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

  // Text for the "true" button (default is "Confirm" if not provided)
  get trueButton(): string {
    return this.data.trueButton ? this.data.trueButton : 'Confirm';
  }

  // Text for the "false" button (default is "Confirm" if not provided)
  get falseButton(): string {
    return this.data.falseButton ? this.data.falseButton : 'Cancel';
  }
}
