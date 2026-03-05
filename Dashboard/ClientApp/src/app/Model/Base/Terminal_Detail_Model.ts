import { Capabilities_Model } from "./Capabilities_Model"

export interface Terminal_Detail_Model
{
	hsn: string | null | undefined
	name: string | null | undefined
	connected: boolean | null | undefined
	deviceType: string | null | undefined
	environment: string | null | undefined
	deviceCapabilities: Capabilities_Model | null | undefined
}
