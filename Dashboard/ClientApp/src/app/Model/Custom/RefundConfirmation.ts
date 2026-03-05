import { GridTransaction_Merchant_Terminal_Split_Model } from "../Base/GridTransaction_Merchant_Terminal_Split_Model";
import { Iotp_Transaction_Detail_Result_Model } from "../Base/Iotp_Transaction_Detail_Result_Model";


export interface refundConfirmation {
  split: Array<GridTransaction_Merchant_Terminal_Split_Model> | null | undefined
  iotp_Transaction_Detail: Iotp_Transaction_Detail_Result_Model | null | undefined
};
