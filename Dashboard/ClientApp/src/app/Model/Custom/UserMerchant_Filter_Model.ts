import { UserTerminal_Filter_Model } from "./UserTerminal_Filter_Model"

export interface UserMerchant_Filter_Model {
  id: number | undefined | null
  mid: string | undefined | null
  terminals: Array<UserTerminal_Filter_Model> | undefined | null
  merchant_Name: string | undefined | null
  short_Name: string | undefined | null
  showTerminals: boolean
  include: boolean
}

