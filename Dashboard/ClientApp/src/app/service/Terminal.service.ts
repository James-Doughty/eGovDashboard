import { Injectable, NgModule } from "@angular/core";
import { GridTerminal_Search_Model } from "../Model/Base/GridTerminal_Search_Model";
import { Terminal_Model } from "../Model/Base/Terminal_Model";
import { GridTerminal_WebApi } from "../WebApi/Base/GridTerminal_WebApi";
import { Terminal_WebApi } from "../WebApi/Base/Terminal_WebApi";

@NgModule({
  imports: [Terminal_WebApi, GridTerminal_WebApi]
})
export class TerminalService {

  constructor(private terminal_WebApi: Terminal_WebApi,
    private gridTerminal_WebApi: GridTerminal_WebApi) {

  }

  by_Merchant_Id = (merchant_Id: number) => {
    return this.terminal_WebApi.By_Merchant_Id(merchant_Id);
  }

  by_Id = (id: number) => {
    return this.terminal_WebApi.By_Id(id);
  }

  save = (__data: Terminal_Model) => {
    return this.terminal_WebApi.Save(__data);
  }

  find_terminals = (gridTerminal_Search: GridTerminal_Search_Model) =>{
    return this.gridTerminal_WebApi.Search(
      gridTerminal_Search
    );
  };

  by_Tid = (tid: string) => {
    return this.terminal_WebApi.By_TID(tid);
  }

}
