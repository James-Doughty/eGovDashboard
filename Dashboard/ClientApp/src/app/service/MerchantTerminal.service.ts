import { Injectable, NgModule } from "@angular/core";
import { GridMerchantTerminal_Search_Model } from "../Model/Base/GridMerchantTerminal_Search_Model";
import { GridMerchantTerminal_WebApi } from "../WebApi/Base/GridMerchantTerminal_WebApi";


@NgModule({
  imports: [GridMerchantTerminal_WebApi]
})
export class MerchantTerminalService {

  constructor(private gridMerchantTerminal_WebApi: GridMerchantTerminal_WebApi) {
  }
  

  search = (gridTransactionResults_Search: GridMerchantTerminal_Search_Model) => {
    // Call the web api
    return this.gridMerchantTerminal_WebApi.Search(gridTransactionResults_Search);
  }

}
