import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountTypeService } from '../../../service/AccountType.service';
import { Account_Type_Model } from '../../../Model/Base/Account_Type_Model';
import * as _ from 'lodash-es';
import { ProcessorService } from '../../../service/ProcessorService.service';
import { Processor_Model } from '../../../Model/Base/Processor_Model';
import { PopupMessageComponent } from '../../../popup-message/popup-message.component';
import { MatDialog } from '@angular/material/dialog';
import { DynamicConfigurationSettingComponent } from '../../../dynamic-configuration-setting/dynamic-configuration-setting.component';
import { Observable, map } from 'rxjs';

@Component({
    selector: 'account-type-configuration',
    imports: [CommonModule, FormsModule, AccountTypeService, DynamicConfigurationSettingComponent,
        ProcessorService, PopupMessageComponent],
    templateUrl: './account-type-configuration.component.html',
    styleUrl: './account-type-configuration.component.scss'
})
export class AccountTypeConfigurationComponent {
  private _isLoadingProcessor: boolean = false;
  private _isLoadingAccountType: boolean = false;
  private _account_Type_Id: number | null | undefined = null;
  private _account_Type: Account_Type_Model | null | undefined = null;
  private _account_Types: Array<Account_Type_Model> = [];
  private _processors: Array<Processor_Model> = [];
  private _configuration: any | null | undefined = null;
  private _onlyActive: boolean = true;

  public get configuration() {
    return this._configuration;
  }

  public get isLoadingAccountType() {
    return this._isLoadingAccountType;
  }

  public get isLoadingProcessor() {
    return this._isLoadingProcessor;
  }

  public get onlyActive() {
    return this._onlyActive;
  }
  public set onlyActive(value: boolean) {
    this._onlyActive = value;
    //Get all of the account types and force a reload of the account types
    this.reload_Account_Types().subscribe(() => {
      this.account_Type = null;
    });    
  }

  public get processors() {
    return this._processors;
  }

  public get processor_id() {
    return this._account_Type?.processor_Id;
  }
  set processor_id(value: number | null | undefined) {
    if (this._account_Type) {
      //Handle a change to the processor
      this._account_Type.processor_Id = value;
      //Reconfigure the processor defaults
      this.setConfiguration();
    }
  }

  public get account_Type() {
    return this._account_Type_Id;
  }
  public set account_Type(value: number | null | undefined) {
    this._account_Type_Id = value;
    if (this._account_Type_Id) {
      //Find the account type if it exists
      this._account_Type = _.find(this.account_Types, (a) => a.id == this._account_Type_Id);
    }
    this.setConfiguration();
  }

  public get account_name() {
      return this._account_Type?.name;
  }
  public set account_name(value: string | null | undefined) {
    if (this._account_Type) {
      this._account_Type.name = value;
    }
  }

  public get account_Types() {
    return this._account_Types;
  }

  constructor(private accountTypeService: AccountTypeService,
    private processorService: ProcessorService,
    private dialog: MatDialog) {
  }

  //Load the Processors and Account Types
  ngOnInit() {
    this.loadProcessors();
    this.loadAccountTypes();
  }

  // Load processors from the service
  private loadProcessors = (): void => {
    this._isLoadingProcessor = true;
    this.processorService.processors().subscribe({
      next: (results) => {
        this._processors = results;
        this._isLoadingProcessor = false;
      },
      error: (error) => {
        console.log('Error loading processors', error);
        this._isLoadingProcessor = false;
      }
    });
  }

  // Load account types from the service
  private loadAccountTypes = () => {
    this._isLoadingAccountType = true;
    this.accountTypeService.accountTypes(this._onlyActive).subscribe(
      {
      next: (results) => {
        this._account_Types = results;
        this._isLoadingAccountType = false;
        },
        error: (error) => {
          console.log('Error loading account types', error);
          this._isLoadingAccountType = false;
        }
    }
    );
  }

  public reload_Account_Types = (): Observable<Account_Type_Model[]> => {
    // Get all of the account types and force a reload of the account types
    return this.accountTypeService.accountTypes(this._onlyActive, true).pipe(
      map(results => {
        this._account_Types = results;
        return results;
      })
    );
  }

  //Save the account type
  public save = ():void =>  {
    if (this._account_Type && this._configuration) {
      //this._account_Type.configuration = JSON.stringify(this.accountTypeService.convertProcessorToAccountType(this._configuration));
      //If the account type is a negative number then it is a new account type
      //Turn the Account Type Id to null so the save will generate a new account type id
      if (this._account_Type.id && this._account_Type.id < 0) {
        this._account_Type.id = null;
      }
      //Save the changes
      this.accountTypeService.save(this._account_Type).subscribe(
        {
          next: (result) => {
            if (result.valid) {
              //Get all of the account types and force a reload of the account types
              this.reload_Account_Types().subscribe(() => {
                //Set the current acccount type to the one that was just saved
                this.account_Type = result.object.id;
                //Reload the confuration
                this.setConfiguration();
                this.openPopup('Account Type', 'Save was successful');
              });
            }
            else {
              this.openPopup('Account Type Save Failed', 'Save failed' + result.exception);
            }
          },
          error: (error) => {
            console.error('Error saving account type:', error);
            this.openPopup('Error', 'Failed to save account type');
          }
        }
      );
    }
  }

  //Create a new Account Type
  public newAccountType = (): void => {
    this._account_Type = {
      configuration: '{}',
      id: -this._account_Types.length,
      processor_Id: null,
      name: null,
      processor: null
    }
    this._account_Type_Id = this._account_Type.id;
  }

  //Cancel the new Account Type
  public canelNewAccountType = (): void => {
    this._account_Type = null;
    this._account_Type_Id = null;
  }

  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

  //Take the current account type and convert it the processor definition
  private setConfiguration = () => {
    if (this._account_Type && this._account_Type.processor_Id) {
      var processor = _.find(this._processors, (p) => p.id == this._account_Type?.processor_Id);
      if (processor && processor.configuration && this._account_Type.configuration) {
        this._configuration = this.accountTypeService.convertAccountTypeToProcessor(this._account_Type, processor);
        console.log('sets configuration', this._configuration);
      }
    }
  }
}
