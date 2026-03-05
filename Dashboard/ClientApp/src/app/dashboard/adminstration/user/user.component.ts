import { Component, EventEmitter, Inject, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ContactTypeComponent } from '../../contact-type/contact-type.component';
import { RoleComponent } from '../../role/role.component';
import { User_Account_Model } from '../../../Model/Base/User_Account_Model';
import { UserPayloadService } from '../../../service/UserPayload.service';
import { DropDownTreeComponent, DropDownTreesModule } from '@progress/kendo-angular-dropdowns';
import { UserMerchant_Model } from '../../../Model/Base/UserMerchant_Model';
import { UserStatusComponent } from '../../user-status/user-status.component';
import { TreeViewModule } from '@progress/kendo-angular-treeview';
import { User_StatusList_Model } from '../../../Model/Base/User_StatusList_Model';
import { MaskedTextBoxModule } from '@progress/kendo-angular-inputs';
import { UserAccountService } from '../../../service/UserAccount.service';
import { UserAccess } from './user-access/user-access.component';
import { UserAccess_Payload_Model } from '../../../Model/Base/UserAccess_Payload_Model';

// Interface for the data passed to the component via dialog
interface UserComponentData {
  id?: number;
  user_account?: User_Account_Model;
  userMerchants?: UserMerchant_Model[];
}

@Component({
    selector: 'user',
    imports: [CommonModule, FormsModule, ContactTypeComponent, RoleComponent, TreeViewModule,
        DropDownTreesModule, UserStatusComponent, MaskedTextBoxModule, UserAccountService],
    providers: [],
    templateUrl: './user.component.html',
    styleUrls: ['./user.component.scss']
})
export class UserComponent {
  @ViewChild("dropdowntree", { static: true }) public dropdowntree: DropDownTreeComponent | null = null;

  // Array to store user merchants
  public userMerchants: Array<UserMerchant_Model> | null | undefined = [];
  public user_payload: UserAccess_Payload_Model | undefined;
  public isLoadingUser: boolean = false;
  public isLoadingContact: boolean = false;
  public isLoadingRole: boolean = false;
  public isLoadingStatus: boolean = false;

  // Internal model for user account
  private _user_account: User_Account_Model = {
    id: null,
    firstName: null,
    lastName: null,
    phone: null,
    email: null,
    contactTypeId: null,
    roleId: null,
    merchant_Terminal_Access: [],
    user_Status_Id: User_StatusList_Model.Request_Pending,
    forms: {
      accountVerified: false,
      password: null,
      passwordExpiration: null,
      passwordExpired: false,
      two_Factor_Authentication: null,
      userName: null
    },
    google: {
      email: null,
      emailVerified: false,
      userId: null
    },
    microsoft: {
      email: null,
      emailVerified: false,
      oid: null,
      tid: null
    }
  };

  public processing: boolean = false;
  public errorMessage: string | null = null;

  // Combined loading state
  get isLoading() {
    return this.isLoadingUser || this.isLoadingContact || this.isLoadingRole || this.isLoadingStatus;
  }

  // Getters and setters for user account properties
  get id() {
    return this._user_account.id;
  }

  get action() {
    return this._user_account.id ? "Edit" : "Add";
  }

  get userName(): string | null | undefined {
    return this._user_account.forms?.userName;
  }
  set userName(value: string | null | undefined) {
    if (this._user_account.forms) {
      this._user_account.forms.userName = value;
    }
  }

  get firstName(): string | null | undefined {
    return this._user_account.firstName;
  }
  set firstName(value: string | null | undefined) {
    this._user_account.firstName = value;
  }

  get lastName(): string | null | undefined {
    return this._user_account.lastName;
  }
  set lastName(value: string | null | undefined) {
    this._user_account.lastName = value;
  }

  get phone(): string | null | undefined {
    return this._user_account.phone;
  }
  set phone(value: string | null | undefined) {
    this._user_account.phone = value;
  }

  get email(): string | null | undefined {
    return this._user_account.email;
  }
  set email(value: string | null | undefined) {
    this._user_account.email = value;
  }

  get contactTypeId(): number | null | undefined {
    return this._user_account.contactTypeId;
  }
  set contactTypeId(value: number | null | undefined) {
    this._user_account.contactTypeId = value;
  }

  get roleId(): number | null | undefined {
    return this._user_account.roleId;
  }
  set roleId(value: number | null | undefined) {
    this._user_account.roleId = value;
  }

  get userStatusId(): number | null | undefined {
    return this._user_account.user_Status_Id;
  }
  set userStatusId(value: number | null | undefined) {
    this._user_account.user_Status_Id = value;
  }

  // Event emitter for processing status
  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  constructor(
    public dialogRef: MatDialogRef<UserComponent>,
    @Inject(MAT_DIALOG_DATA) public data: UserComponentData,
    private userAccountService: UserAccountService,
    private userPayloadService: UserPayloadService,
    private dialog: MatDialog // Inject MatDialog for opening dialogs
  ) {
    this.init(data.id);
  }

  // Initialize the component
  public init(id: number | null | undefined) {
    this.isLoadingUser = true;
    this.userPayloadService.get_User().subscribe(user_payload => {
      this.user_payload = user_payload;
      if (id) {
        this._user_account.id = id;
        this.userAccountService.by_Id(this._user_account).subscribe((results) => {
          this._user_account = results;
          if (this._user_account?.merchant_Terminal_Access) {
            this.userMerchants = this._user_account?.merchant_Terminal_Access;
          }
          this.isLoadingUser = false;
        });
      } else {
        this.isLoadingUser = false;
      }
    });
  }

  // Handle save button click
  public onSaveClick() {
    this.errorMessage = null;
    if (this._user_account) {
      const cloned = { ...this._user_account };

      this.processing = true;
      this.userAccountService.save(cloned).subscribe({
        next: (results) => {
          if (results.valid) {
            this._user_account = results.object;
            this.dialogRef.close(this._user_account.id);
            this.processingEvent.emit(true);
          }
        },
        error: (errors: any) => {
          this.errorMessage = errors;
          this.processing = false;
        }
      });
    }
  }

  // Handle close button click
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Open user access dialog
  public changeAccess() {
    console.log('change access');
    this.openUserAccessDialog();
  }

  private openUserAccessDialog = () => {
    const dialogRef = this.dialog.open(UserAccess, {
      data: {
        user_account: this._user_account?.merchant_Terminal_Access,
        userMerchants: this.user_payload?.merchant_Terminal_Access
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      console.log('The dialog was closed', result);
      if (result?.data) {
        this._user_account.merchant_Terminal_Access = result.data;
        this.userMerchants = this._user_account.merchant_Terminal_Access;
      }
    });

    if (this.dropdowntree) {
      this.dropdowntree.toggle(false);
    }
  }

  // Get sorted user merchants with non-null access levels
  public get userMerchantsSorted() {
    const userMerchants = this.userMerchants?.filter((merchant) => {
      if (merchant.merchant_Level_Access) {
        return merchant;
      }
      if (merchant.terminals) {
        const terminals = merchant.terminals.filter((terminal) => terminal.terminal_Level_Access);
        merchant.terminals = terminals;
        if (terminals.length > 0) {
          return merchant;
        }
      }
      return null;
    });

    if (userMerchants) {
      return userMerchants.sort((a, b) => {
        const nameCompare = (a.merchant_Name || "").localeCompare(b.merchant_Name || "");
        if (nameCompare !== 0) return nameCompare;

        const terminalA = a.terminals?.[0]?.terminal_Name || "";
        const terminalB = b.terminals?.[0]?.terminal_Name || "";
        return terminalA.localeCompare(terminalB);
      });
    }
    else {
      return [];
    }
  }

  // Toggle the dropdown tree visibility
  public toggleTree() {
    if (this.dropdowntree) {
      this.dropdowntree.selectedKeys = [];
      this.dropdowntree.toggle(!this.dropdowntree.isOpen);
    }
  }
}

