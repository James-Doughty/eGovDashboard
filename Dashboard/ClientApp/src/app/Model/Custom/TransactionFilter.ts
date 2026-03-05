import { amountFilter } from "./AmountFilter";
import { Iotp_Transaction_Status_Filter_Model } from "./Iotp_Transaction_Status_Filter_Model";
import { transactionDateFilters } from "./TransactionDateFilters";
import { UserMerchant_Filter_Model } from "./UserMerchant_Filter_Model";

export interface transactionFilter {
  activeFilters: transactionDateFilters,
  userMerchant_Filter: UserMerchant_Filter_Model[] | null | undefined,
  location_filter: string,
  amount_Filter: amountFilter | undefined,
  status_Filter: Iotp_Transaction_Status_Filter_Model[]
}
