import { Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model } from "../Base/Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model";
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from "../Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model";
import { Iotp_Transaction_Detail_Result_Model } from "../Base/Iotp_Transaction_Detail_Result_Model";

export interface RefundCancelConfirmation {
  iotp_Transaction_Detail_Result: Iotp_Transaction_Detail_Result_Model | null | undefined
  iotp_Trans_Refund: Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model | null | undefined
  merchant_Terminal_Split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined
};
