import { Component, Inject } from '@angular/core';
import { NotificationTypeService } from '../../../../service/NotificationType.service';
import { Notification_Type_Model } from '../../../../Model/Base/Notification_Type_Model';
import { DynamicConfigurationSettingComponent } from '../../../../dynamic-configuration-setting/dynamic-configuration-setting.component';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import * as _ from 'lodash-es';
import { UserMerchant_Model } from '../../../../Model/Base/UserMerchant_Model';
import { UserAccess_Payload_Model } from '../../../../Model/Base/UserAccess_Payload_Model';
import { UserPayloadService } from '../../../../service/UserPayload.service';
import { GridModule } from '@progress/kendo-angular-grid';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { Notification_Terminals_Model } from '../../../../Model/Base/Notification_Terminals_Model';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Notification_Terminals } from '../../../../service/Notification_Terminals.service';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';

@Component({
    selector: 'notification',
    imports: [CommonModule, FormsModule, NotificationTypeService, DynamicConfigurationSettingComponent,
        GridModule, MatCheckboxModule, Notification_Terminals, PopupMessageComponent],
    providers: [NotificationTypeService],
    templateUrl: './notification.component.html',
    styleUrl: './notification.component.scss'
})
export class NotificationComponent {
  // Define class properties
  public user_payload: UserAccess_Payload_Model | undefined;
  public name_filter: string | null | undefined;
  public notificationTypes: Array<Notification_Type_Model> = [];
  public loadingNotificationTypes: boolean = false;
  public loadingNotification: boolean = false;
  public userMerchants: Array<UserMerchant_Model> = [];
  public configuration: any = null;
  public notification_Terminal_Model: Notification_Terminals_Model = {
    configuration: null,
    terminals: [],
    notification_Type_Id: null,
    notification_Id: null
  };

  // Getter for determining action type (Add/Edit)
  get action() {
    return this.notification_Terminal_Model.notification_Id ? "Edit" : "Add";
  }

  // Getter and setter for notification type ID
  public get notificationTypeId() {
    return this.notification_Terminal_Model.notification_Type_Id;
  }
  public set notificationTypeId(value: number | undefined | null) {
    this.notification_Terminal_Model.notification_Type_Id = value;
    this.setConfiguration();
  }

  // Get the list of merchants with optional filtering based on merchant name and terminal name
  get merchants() {
    const filteredMerchants = _.filter(this.userMerchants, (merchant) => {
      if (this.name_filter === null || this.name_filter === undefined) {
        return true;
      }
      const lowercaseFilter = this.name_filter.toLowerCase();
      const matchingTerminals = merchant.terminals?.filter((terminal) =>
        terminal.terminal_Name?.toLowerCase().includes(lowercaseFilter)
      );
      if (matchingTerminals && matchingTerminals.length > 0) {
        merchant.terminals = matchingTerminals;
        return true;
      }
      return merchant.merchant_Name?.toLowerCase().includes(lowercaseFilter);
    });

    return filteredMerchants || [];
  }

  // Constructor
  constructor(
    public dialogRef: MatDialogRef<NotificationComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private notification_Terminals: Notification_Terminals,
    private notificationTypeService: NotificationTypeService,
    private userPayloadService: UserPayloadService,
    private dialog: MatDialog) {
  }

  // Lifecycle hook
  ngOnInit() {
    this.loadUserPayload();
  }

  // Load user payload data
  private loadUserPayload() {
    this.userPayloadService.get_User(true).subscribe((results) => {
      this.user_payload = results;
      if (this.user_payload?.merchant_Terminal_Access) {
        this.userMerchants = this.user_payload.merchant_Terminal_Access;
      }
      this.loadNotificationTypes();
    });
  }

  // Load notification data
  private loadNotification() {
    if (this.data.id) {
      this.loadingNotification = true;
      this.notification_Terminals.by_Id(this.data.id).subscribe((results) => {
        if (results) {
          this.notification_Terminal_Model = results;
          this.loadingNotification = false;
        }
        this.setConfiguration();
      })
    }
  }

  // Load notification types
  private loadNotificationTypes = () => {
    this.loadingNotificationTypes = true;
    this.notificationTypeService.notificationTypes().subscribe((results) => {
      this.notificationTypes = results;
      this.loadingNotificationTypes = false;
      this.loadNotification();
    });
  }

  // Check if the user has access to a specific merchant
  public hasMerchantAccess(merchantId: number | null | undefined): boolean | null | undefined {
    if (merchantId && this.notification_Terminal_Model.terminals) {
      const matchingTerminals = _.filter(this.notification_Terminal_Model.terminals, (m) => {
        return m.merchant_Id === merchantId;
      });
      var merchant = _.find(this.userMerchants, { id: merchantId });
      if (merchant) {
        return merchant.terminals?.length === (matchingTerminals?.length || 0);
      }
    }
    return false;
  }

  // Check if the user has access to a specific terminal within a merchant
  public hasTerminalAccess(terminalId: number | null | undefined): boolean | null | undefined {
    if (terminalId) {
      return _.some(this.notification_Terminal_Model.terminals, { id: terminalId });
    }
    return false;
  }

  // Toggle the access level of a specific terminal within a merchant
  public changeTerminalAccess(merchantId: number | null | undefined, terminalId: number | null | undefined): void {
    if (merchantId && terminalId) {
      const existingTerminalIndex = _.findIndex(this.notification_Terminal_Model.terminals, { id: terminalId });
      if (!this.notification_Terminal_Model.terminals) {
        this.notification_Terminal_Model.terminals = [];
      }
      if (existingTerminalIndex !== -1) {
        this.notification_Terminal_Model.terminals.splice(existingTerminalIndex, 1);
      } else {
        const merchant = this.userMerchants.find((m) => m.id === merchantId);
        const terminal = merchant?.terminals?.find((t) => t.id === terminalId);
        if (merchant && terminal) {
          this.notification_Terminal_Model.terminals.push({
            id: terminal.id,
            merchant_Id: merchant.id,
            terminal_Name: terminal.terminal_Name
          });
        }
      }
    }
  }

  // Toggle the access level of a specific merchant
  public changeMerchantLevelAccess(merchantId: number | null | undefined) {
    if (merchantId) {
      if (this.hasMerchantAccess(merchantId) && this.notification_Terminal_Model.terminals) {
        _.remove(this.notification_Terminal_Model.terminals, { merchant_Id: merchantId });
      } else {
        const merchant = this.userMerchants.find((m) => m.id === merchantId);
        if (merchant && merchant.terminals) {
          merchant.terminals.forEach((terminal) => {
            if (!this.notification_Terminal_Model.terminals) {
              this.notification_Terminal_Model.terminals = [];
            }
            this.notification_Terminal_Model.terminals.push({
              id: terminal.id,
              merchant_Id: merchantId,
              terminal_Name: terminal.terminal_Name
            });
          });
        }
      }
    }
  }

  // Save method
  public save() {
    if (this.configuration) {
      this.notification_Terminal_Model.notification_Type_Id = this.notificationTypeId;
      const notification_Type = this.notificationTypeService.convertNotificationTypeToNotification(
        this.configuration
      );
      this.notification_Terminal_Model.configuration = JSON.stringify(notification_Type);
      console.log('notification_Type', notification_Type);
      this.notification_Terminals.save(this.notification_Terminal_Model).subscribe(
        {
          next: (results) => {
            if (results.valid) {
              this.dialogRef.close(results);
            }
            else {
              this.openPopup('Notification Save Failed', 'Save failed' + results.exception);
            }
          },
          error: (error) => {
            console.error('Error saving notification:', error);
            this.openPopup('Error', 'Failed to save notification');
          }
        });
    }
  }

  // Cancel method
  public cancel() {
    this.dialogRef.close();
  }

  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }


  // Set configuration method
  private setConfiguration = () => {
    if (this.notification_Terminal_Model.notification_Type_Id) {
      this.configuration = _.find(this.notificationTypes, (n) => n.id == this.notification_Terminal_Model.notification_Type_Id);
      if (this.configuration) {
        //if (!this.notification_Terminal_Model.configuration) {
        //  this.notification_Terminal_Model.configuration = "{}"
        //}
        this.configuration = this.notificationTypeService.convertNotificationToNotificationType(this.notification_Terminal_Model, this.configuration);
      }
    }
  }
}
