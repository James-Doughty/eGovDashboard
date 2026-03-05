import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatCheckboxChange, MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { PopupMessageComponent } from '../popup-message/popup-message.component';

@Component({
    selector: 'dynamic-configuration-setting',
    imports: [CommonModule, FormsModule, MatCheckboxModule, InputsModule, MatDialogModule],
    templateUrl: './dynamic-configuration-setting.component.html',
    styleUrls: ['./dynamic-configuration-setting.component.scss']
})
export class DynamicConfigurationSettingComponent {
  // Input property to receive configuration setting
  @Input() setting: any | null | undefined;
  // Input property to control whether the setting is enabled
  @Input() allowEnabled: boolean = true;

  // Boolean variable to track whether the setting is enabled
  public enabled: boolean = false;

  constructor(private dialog: MatDialog) { }

  ngOnInit() {
    // Initialize 'enabled' based on whether 'setting' is provided
    this.enabled = !!this.setting;
  }

  // Getter to retrieve keys of the 'setting' object
  get objectKeys(): string[] | null {
    return this.setting ? Object.keys(this.setting) : null;
  }

  // Getter for the setting
  get typeofObject() {
    return typeof this.setting === 'object' ? this.setting : {};
  }

  // Function to check if a value is an object
  isObject = (value: any): boolean => {
    return typeof value === 'object' && value !== null && value !== undefined;
  }

  // Function to check if the setting is used/enabled
  get isUsed(): boolean {
    return this.enabled;
  }

  // Function to retrieve the data type of the setting
  get dataType(): string | undefined {
    return this.setting?.dataType;
  }

  // Function to retrieve the required status of the setting
  get required(): boolean | undefined {
    return this.setting?.required ? this.setting?.required : false;
  }

  // Getter to retrieve the default value of the setting
  get default(): any {
    // Convert default value based on data type if applicable
    if ((this.setting?.dataType === "numeric" || this.setting?.dataType === "decimal") && this.setting?.default) {
      return <number>this.setting?.default;
    } else if ((this.setting?.dataType === "boolean") && this.setting?.default) {
      return <boolean>this.setting?.default;
    } else {
      return this.setting?.default;
    }
  }

  // Setter to set the default value of the setting
  set default(value: any) {
    if (value !== null && value !== undefined) {
      // Convert value to appropriate data type if applicable
      if ((this.setting?.dataType === "numeric" || this.setting?.dataType === "decimal") && this.setting?.default) {
        this.setting.default = <number>value;
      } else if ((this.setting?.dataType === "boolean") && this.setting?.default) {
        this.setting.default = <boolean>value;
      } else {
        this.setting.default = value;
      }
    } else {
      this.setting.default = value;
    }
  }

  // Function to retrieve the description of the setting
  get description(): string | undefined {
    return this.setting?.description;
  }

  // Function to retrieve the help text of the setting
  get helpText(): string | undefined {
    return this.setting?.helpText;
  }

  // Function to handle the change of setting's usage/enabled status
  changeUsed(event: MatCheckboxChange): void {
    this.enabled = event.checked;
    // If the setting is a boolean type and enabled, set default to false; otherwise, set default to null
    if (event.checked && this.setting?.dataType === 'boolean') {
      this.setting.default = false;
    } else {
      this.setting.default = null;
    }
  }

  // Getter to retrieve the selection options of the setting (if any)
  get dropdownlist_Selection(): any[] | undefined {
    return this.setting?.options;
  }

  // Function to open help popup
  public showHelpPopup(message: string | null | undefined): void {
    this.dialog.open(PopupMessageComponent, {
      data: {
        html: message,
        title: "Help"
      }
    });
  }
}
