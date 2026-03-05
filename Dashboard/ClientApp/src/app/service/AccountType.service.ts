import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Account_Type_Model } from "../Model/Base/Account_Type_Model";
import { Account_Type_WebApi } from "../WebApi/Base/Account_Type_WebApi";
import { Processor_Model } from "../Model/Base/Processor_Model";
import { DynamicConfiguration } from "./DynamicConfiguration.service";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Account_Type_WebApi, DynamicConfiguration]
})
export class AccountTypeService {

  // Array to store account types fetched from the API
  private _accountTypes: Array<Account_Type_Model> = [];

  // Flag to track if data is already loaded
  private isDataLoaded = false;

  constructor(private accountTypeWebApi: Account_Type_WebApi,
    private dynamicConfiguration: DynamicConfiguration) {
  }

  // Method to fetch account types from the API
  // If reload is true, force reload data from the API
  accountTypes = (onlyActive: boolean,reload: boolean | null | undefined = null): Observable<Array<Account_Type_Model>> => {
    if (reload) {
      this.isDataLoaded = false;
    }
    if (this.isDataLoaded) {
      // Data is already loaded, return it as an Observable
      return of(this._accountTypes);
    } else {
      // Data is not loaded, fetch it from the web API
      return this.accountTypeWebApi.List(onlyActive).pipe(
        tap((results) => {
          this._accountTypes = results;
          this.isDataLoaded = true;
        }),
        catchError(this.handleError<Array<Account_Type_Model>>('fetching account types', []))
      );
    }
  }

  // Method to fetch an account type by its ID
  by_Id = (id: number): Observable<Account_Type_Model> => {
    return this.accountTypeWebApi.By_Id(id).pipe(
      catchError(this.handleError<Account_Type_Model>('fetching account type by ID'))
    );
  }

  // Method to save an account type
  save = (__data: Account_Type_Model): Observable<Action_Result_Model> => {
    return this.accountTypeWebApi.Save(__data).pipe(
      catchError(this.handleError<Action_Result_Model>('saving account type'))
    );
  }

  // Method to convert an account type to processor configuration
  convertAccountTypeToProcessor = (accountType: Account_Type_Model, processor: Processor_Model): any => {
    if (processor.configuration && accountType.configuration) {
      const configuration = this.populateProcessorParameters(this.dynamicConfiguration.mergeDefaults(JSON.parse(processor.configuration),
        JSON.parse(accountType.configuration)));
      console.log('configuration', configuration);
      return configuration;
    }
    return null;
  }

  // Method to populate processor parameters
  private populateProcessorParameters = (layout: any): any => {
    if (layout && layout.CardConnect && layout.CardConnect.Processor &&
      layout.CardConnect.Processor.default) {
      const processorDefault = layout.CardConnect.Processor.default;

      // Parse the default value to extract query string parameters
      const queryString = processorDefault.split('?')[1];
      if (queryString) {
        layout.CardConnect.Processor.default = processorDefault.split('?')[0];
        const params = new URLSearchParams(queryString);
        params.forEach((value, key) => {
          var dataType = 'unknown';
          if (layout.CardConnect.Processor.Parameters[key]) {
            dataType = layout.CardConnect.Processor.Parameters[key].dataType;
          }
          else {
            console.error('could not find field', key);
          }
          layout.CardConnect.Processor.Parameters[key].default = value;
        });
      }
    }
    return layout;
  }

  // Method to convert processor configuration to an account type
  public convertProcessorToAccountType = (processor: any) => {
    if (processor) {
      return this.dynamicConfiguration.mergeLayouts(this.mergeParametersIntoProcessorURL(processor));
    }
    return null;
  }

  // Method to merge parameters into processor URL
  mergeParametersIntoProcessorURL = (data: any) => {
    if (!data.CardConnect) {
      return data;
    }   

    // Extract the Processor object
    const processor = data.CardConnect.Processor;

   // Extract the parameters object
    const parameters = processor.Parameters;

    // Initialize an empty array to store key-value pairs
    const keyValuePairs = [];

    // Iterate through parameters and construct key-value pairs
    console.log('entries', Object.entries(parameters));
    for (const [key, value] of Object.entries(parameters)) {
      var val = (<any>value).default;
      if (val !== null && val !== undefined) {
        keyValuePairs.push(`${encodeURIComponent(key)}=${encodeURIComponent(val)}`);
      }
    }

    // Convert key-value pairs array to a query string
    const queryString = keyValuePairs.join('&');
    console.log('queryString', queryString);

    // Append the query string to the Processor URL
    var processorDefault = processor.default.split('?')[0];
    const processorURLWithParameters = `${processorDefault}?${queryString}`;

    // Update the Processor URL in the data object
    data.CardConnect.Processor.default = processorURLWithParameters;

    // Return the updated data object
    return data;
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
