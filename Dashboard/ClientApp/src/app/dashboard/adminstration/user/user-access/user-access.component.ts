import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { GridModule } from '@progress/kendo-angular-grid';
import { FormsModule } from '@angular/forms';
import { UserMerchant_Model } from '../../../../Model/Base/UserMerchant_Model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { UserAccess_Payload_Model } from '../../../../Model/Base/UserAccess_Payload_Model';

@Component({
    selector: 'user-access',
    imports: [CommonModule,
        GridModule,
        FormsModule,
        MatCheckboxModule],
    templateUrl: './user-access.component.html',
    styleUrls: ['./user-access.component.scss']
})
export class UserAccess {

  public user_payload: UserAccess_Payload_Model | undefined;
  public name_filter: string | null | undefined;
  public user_account: Array<UserMerchant_Model>;
  public userMerchants: Array<UserMerchant_Model>;

  constructor(
    public dialogRef: MatDialogRef<UserAccess>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {
    this.user_account = JSON.parse(JSON.stringify(data.user_account));
    this.userMerchants = data.userMerchants;
  }

  // Check if the user has access to a specific merchant
  public hasMerchantAccess(merchantId: number | null | undefined): boolean | null | undefined {
    if (merchantId) {
      // Find the merchant in the user's access list
      const merchant = this.user_account.find((m) => m.id == merchantId);
      if (merchant) {
        // Return the merchant level access status
        return merchant.merchant_Level_Access;
      }
    }
    // Return false if no merchant or invalid ID
    return false;
  }

  // Check if the user has access to a specific terminal within a merchant
  public hasTerminalAccess(merchantId: number | null | undefined, terminalId: number | null | undefined): boolean | null | undefined {
    if (merchantId) {
      // Find the merchant in the user's access list
      const merchant = this.user_account.find((m) => m.id == merchantId);
      if (merchant && merchant.terminals) {
        // Find the terminal in the merchant's terminals list
        const terminal = merchant.terminals.find((t) => t.id == terminalId || (!terminalId && t.terminal_Level_Access));
        console.log(terminal);
        if (terminal) {
          // Return the terminal level access status
          return terminal.terminal_Level_Access;
        }
      }
    }
    // Return false if no merchant or invalid ID
    return false;
  }


  // Add a new merchant to the user's merchant access list
  private addMerchant(merchantId: number | null | undefined): UserMerchant_Model | undefined {
    // Find the merchant in the available merchants list
    const merchant = this.userMerchants.find((m) => m.id == merchantId);
    if (merchant) {
      // Create a new merchant object with default values
      const newMerchant: UserMerchant_Model = {
        id: merchant.id,
        merchant_Level_Access: false,
        merchant_Name: merchant.merchant_Name,
        mid: merchant.mid,
        short_Name: merchant.short_Name,
        terminals: []
      };

      // Add the new merchant to the user's merchant access list
      if (this.user_account) {
        this.user_account.push(newMerchant);
      }

      // Return the newly added merchant
      return newMerchant;
    }

    // Return undefined if no matching merchant is found
    return undefined;
  }

  // Add a new terminal to the user's access within a specific merchant
  private addTerminal(merchantId: number | null | undefined, terminalId: number | null | undefined) {
    var new_Terminal;
    // Check if both merchantId and terminalId are valid
    if (merchantId && terminalId) {
      // Find the merchant in the available merchants list
      const merchant = this.userMerchants.find((m) => m.id == merchantId);
      if (merchant?.terminals) {
        // Find the terminal in the merchant's terminals list
        const terminal = merchant.terminals.find((t) => t.id == terminalId);
        // Find the corresponding merchant in the user's merchant access list
        const userMerchant = this.user_account.find((m) => m.id == merchantId);

        // If the terminal is found and the user's merchant access is available
        if (userMerchant?.terminals && terminal) {
          new_Terminal = {
            id: terminal.id,
            terminal_Level_Access: true,
            terminal_Name: terminal.terminal_Name,
            tid: terminal.tid
          };
          // Push the new terminal to the user's terminal access list
          userMerchant.terminals.push(new_Terminal);
        }
      }
    }
    return new_Terminal;
  }

  // Toggle the access level of a specific terminal within a merchant
  public changeTerminalAccess(merchantId: number | null | undefined, terminalId: number | null | undefined): void {
    // Check if the merchantId is valid
    if (merchantId) {
      // Find the merchant in the user's merchant access list
      let merchant = this.user_account.find((m) => m.id == merchantId);

      // If the merchant doesn't exist, add it to the user's access
      if (!merchant) {
        merchant = this.addMerchant(merchantId);
      }

      // If the merchant exists
      if (merchant && merchant.terminals) {
        // Find the terminal in the merchant's terminals list
        let terminal = merchant.terminals.find((t) => t.id == terminalId);
        console.log('changeTerminalAccess', merchantId, terminalId, terminal, merchant);

        // If the terminal exists, toggle its access level
        if (terminal) {
          terminal.terminal_Level_Access = !terminal.terminal_Level_Access;
        } else {
          // If the terminal doesn't exist, add it to the user's access
          terminal = merchant.terminals?.find((t) => t.id == terminalId);
          console.log('merchant.terminals', merchant.terminals, terminal);
          if (terminal) {
            terminal.terminal_Level_Access = !terminal.terminal_Level_Access;
          } else {
            this.addTerminal(merchantId, terminalId);
          }
          console.log('this.user_account', this.user_account);
        }
      }
    }
  }

  // Toggle the access level of a specific merchant
  public changeMerchantLevelAccess(merchantId: number | null | undefined): void {
    // Check if the merchantId is valid
    if (merchantId) {
      // Find the merchant in the user's merchant access list
      let merchant = this.user_account.find((m) => m.id == merchantId);

      // If the merchant doesn't exist, add it to the user's access
      if (!merchant) {
        merchant = this.addMerchant(merchantId);
      }

      console.log('merchant exists', merchant);

      // If the merchant exists, toggle its merchant level access
      if (merchant) {
        merchant.merchant_Level_Access = !merchant.merchant_Level_Access;

        console.log('add terminals');
        if (merchant.merchant_Level_Access) {
          this.userMerchants.forEach((_merchant) => {
            _merchant.terminals?.forEach((terminal) => {
              // Find the terminal in the merchant's terminals list
              if (merchant?.terminals) {
                let _terminal = merchant.terminals.find((t) => t.id == terminal.id);
                console.log('add terminal?', _terminal);
                if (!_terminal) {
                  _terminal = this.addTerminal(merchantId, terminal.id);
                }
                if (_terminal) {
                  _terminal.terminal_Level_Access = false;
                }
              }
            });
          });
        }
        else {
          merchant.terminals?.forEach((terminal) => {
            terminal.terminal_Level_Access = true;
          });
        }
      }
    }
  }


  // Get the list of merchants with optional filtering based on merchant name and terminal name
  get merchants() {
    // Use optional chaining to handle potential null or undefined userMerchants
    const filteredMerchants = this.userMerchants?.filter((merchant) => {
      // If name_filter is null or undefined, allow all merchants
      if (this.name_filter === null || this.name_filter === undefined) {
        return true;
      }

      // Convert the filter to lowercase for case-insensitive comparison
      const lowercaseFilter = this.name_filter.toLowerCase();

      // Filter terminals based on the terminal name
      const matchingTerminals = merchant.terminals?.filter((terminal) =>
        terminal.terminal_Name?.toLowerCase().includes(lowercaseFilter)
      );

      // If there are matching terminals, update merchant.terminals and return true
      if (matchingTerminals && matchingTerminals.length > 0) {
        merchant.terminals = matchingTerminals;
        return true;
      }

      // Check if merchant_Name matches the filter (case-insensitive)
      return merchant.merchant_Name?.toLowerCase().includes(lowercaseFilter);
    });

    // Return the filtered merchants or an empty array if filteredMerchants is falsy
    return filteredMerchants || [];
  }

  public onSaveClick(){
    this.dialogRef.close({
      data: this.user_account
    });
  }

  public onCloseClick() {
    this.dialogRef.close({
      data: null
    });
  }
}
