import { Device_Capabilities_Model } from "./Device_Capabilities_Model"

export interface Device_Terminal_Detail_Model
{
	hsn: string | null | undefined
	name: string | null | undefined
	connected: boolean | null | undefined
	deviceType: string | null | undefined
	environment: string | null | undefined
	deviceCapabilities: Device_Capabilities_Model | null | undefined
}
