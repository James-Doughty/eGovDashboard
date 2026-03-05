import { Component } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { NotificationComponent } from './notification/notification.component';
import { GridModule } from '@progress/kendo-angular-grid';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Notification_Terminals } from '../../../service/Notification_Terminals.service';
import { Notification_Terminals_Model } from '../../../Model/Base/Notification_Terminals_Model';

@Component({
    selector: 'notifications',
    imports: [CommonModule, FormsModule, GridModule, NotificationComponent, Notification_Terminals],
    templateUrl: './notifications.component.html',
    styleUrl: './notifications.component.scss'
})
export class NotificationsComponent {
  public loading: boolean = false;
  public notifications: Array<Notification_Terminals_Model> = [];

  constructor(private dialog: MatDialog, private notification_Terminals: Notification_Terminals) {

  }

  ngOnInit() {
    this.loadNotifications();
  }

  private loadNotifications() {
    this.loading = true;
    this.notification_Terminals.by_User_Id().subscribe((results) => {
      this.notifications = results;
      this.loading = false;
    });
  }

  // Function to open dialog for adding a new notification
  public showAddNotification() {
    this.openNotificationDialog(null);
  }

  public parseConfiguration(configuration: string | null | undefined) {
    var output = "";
    if (configuration) {
      var data = JSON.parse(configuration);
      if (data) {
        if (data.Email) {
          if (data.Email.To) {
            output = "To:" + data.Email.To + "   ";
          }
          if (data.Email.CC) {
            output += "CC:" + data.Email.CC + "   ";
          }          
          if (data.Email.BCC) {
            output += "BCC:" + data.Email.BCC + "   ";
          }          
        }
        if (data.Post) {
          if (data.Post.URL) {
            output = "URL:" + data.Post.URL + "   ";
          }
          if (data.Post.DataType) {
            output += "DataType:" + data.Post.DataType + "   ";
          }
          if (data.Post.Credentials) {
            if (data.Post.Credentials.UserName) {
              output += "Credentials:" + data.Post.Credentials.UserName + "   Passowrd:***";
            }          
          }          
        }
      }
    }
    return output;
  }

  public showEditNotification(id: number | null) {
    this.openNotificationDialog(id);
  }

  // Helper function to open device dialog
  private openNotificationDialog(id: number | null): void {
    const dialogRef = this.dialog.open(NotificationComponent, { data: { id } });
    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadNotifications();
      }
    });
  }
}
