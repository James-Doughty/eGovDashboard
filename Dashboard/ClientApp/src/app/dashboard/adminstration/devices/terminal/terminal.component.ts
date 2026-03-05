import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { DeviceService } from '../../../../service/Device.service';
import { Device_Model } from '../../../../Model/Base/Device_Model';
import { Device_Session_Model } from '../../../../Model/Base/Device_Session_Model';
import { Device_Read_Manual_Model } from '../../../../Model/Base/Device_Read_Manual_Model';
import { Device_Read_Card_Model } from '../../../../Model/Base/Device_Read_Card_Model';

@Component({
    selector: 'terminal',
    imports: [CommonModule, FormsModule, PopupMessageComponent, DeviceService],
    templateUrl: './terminal.component.html',
    styleUrl: './terminal.component.scss'
})
export class TerminalComponent {
  private _device: Device_Model = {
    reference_Name: null,
    hsn: null,
    id: null,
    account_Type_Id: null,
    merchantId: null,
    terminalId: null
  };
  private device_Read_Card: Device_Read_Card_Model = {
      hsn: undefined,
      amount: undefined,
      includeAmountDisplay: undefined,
      includeSignature: undefined,
      signatureFormat: undefined,
      gzipSignature: undefined,
      signatureDimensions: undefined,
      signatureImageType: undefined,
      confirmAmount: undefined,
      beep: undefined,
      aid: undefined,
      includePIN: undefined,
      deviceSession: undefined
  }

  private device_Read_Manual: Device_Read_Manual_Model = {
      hsn: undefined,
      amount: undefined,
      includeSignature: undefined,
      gzipSignature: undefined,
      signatureDimensions: undefined,
      signatureImageType: undefined,
      includeAmountDisplay: undefined,
      signatureFormat: undefined,
      beep: undefined,
      includeExpirationDate: undefined,
      deviceSession: undefined
  }
  private _session_key: Device_Session_Model | null | undefined = undefined;
  private _isLoading: boolean = false;
  private _isProcessing: boolean = false;
  private _isWaiting: boolean = false;
  private _confirmAmount: boolean = false;
  private _display_text: string | null | undefined = null;
  private _amount: number = 1.00;
  private _prompt: string | undefined = undefined;
  private _format: string = "AN1,32";
  private _beep: boolean = true;

  public get session_key() {
    return this._session_key;
  }
  public set session_key(value: Device_Session_Model | null | undefined) {
    this._session_key = value;
  }

  public get display_text() {
    return this._display_text;
  }
  public set display_text(value: string | null | undefined) {
    this._display_text = value;
  }

  public get confirmAmount() {
    return this._confirmAmount;
  }
  public set confirmAmount(value: boolean) {
    this._confirmAmount = value;
  }

  public get isWaiting() {
    return this._isWaiting;
  }
  public set isWaiting(value: boolean) {
    this._isWaiting = value;
  }

  public get isProcessing() {
    return this._isProcessing;
  }
  public set isProcessing(value: boolean) {
    this._isProcessing = value;
  }

  public get isLoading() {
    return this._isLoading;
  }
  public set isLoading(value: boolean) {
    this._isLoading = value;
  }

  public get prompt() {
    return this._prompt;
  }
  public set prompt(value: string | undefined) {
    this._prompt = value;
  }

  public get amount() {
    return this._amount;
  }
  public set amount(value: number) {
    this._amount = value;
  }

  public get hsn() {
    return this._device.hsn;
  }
  public set hsn(id: string | null | undefined) {
    this._device.hsn = id;
  }

  public get beep() {
    return this._beep;
  }
  public set beep(id: boolean) {
    this._beep = id;
  }

  constructor(
    public dialogRef: MatDialogRef<TerminalComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private deviceService: DeviceService,
    private dialog: MatDialog
  ) {    
  }

  ngOnInit() {
    this.init(this.data.id);
  }

  public init = (id: number | null | undefined): void => {
    //Load the device
    this.isLoading = true;
    if (id) {
      this.deviceService.by_Id(id).subscribe((device) => {
        this._device = device;
        this.isLoading = false;
      });
    }
  }

  connect() {
    //Connect to the device
    if (this.hsn) {
      this.deviceService.connect(this.hsn).subscribe((data) => {
        this.session_key = data;
        console.log('session_key', this.session_key);
      });
    }
  }

  disconnect()
  {
    //Disconnect from the device
    if (this.session_key && this.hsn) {
      this.deviceService.disconnect({
        deviceSession: this.session_key,
        hsn: this.hsn
      }).subscribe((results) => {
        if (!results) {
          this.openPopup("Error", "Disconnect Failed");
        }
      });
    }
  }

  ping() {
    //Ping the device
    if (this.session_key && this.hsn) {
      this.deviceService.ping({
        deviceSession: this.session_key,
        hsn: this.hsn
      }).subscribe((results) => {
        if (results)
        {
          this.openPopup("Pinged", "Device was pinged");
        }
        else
        {
          this.openPopup("Error", "Ping Failed");
        }
      });
    }
  }

  terminalDetails() {
    //Get the terminal details
    if (this.hsn) {
      this.isWaiting = true;
      this.deviceService.terminalDetails(
        this.hsn
      ).subscribe((results) => {
        this.isWaiting = false;
        if (results) {
          var terminal_details_response = "";
          terminal_details_response += "Connected:" + results.connected + "<br\>";
          terminal_details_response += "Environment:" + results.environment + "<br\>";
          terminal_details_response += "Name:" + results.name + "<br\>";
          terminal_details_response += "Device Type:" + results.deviceType + "<br\>" + "<br\>";
          terminal_details_response += "Device Capabilities:" + "<br\><br\>";
          terminal_details_response += "EMV:" + results.deviceCapabilities?.emv + "<br\>";
          terminal_details_response += "MSR:" + results.deviceCapabilities?.msr + "<br\>";
          terminal_details_response += "NFC:" + results.deviceCapabilities?.nfc + "<br\>";
          terminal_details_response += "Pin Pad:" + results.deviceCapabilities?.pinPad + "<br\>";
          terminal_details_response += "Printer:" + results.deviceCapabilities?.printer + "<br\>";
          terminal_details_response += "Screen Dimension X:" + results.deviceCapabilities?.screenDimensionX + "<br\>";
          terminal_details_response += "Screen Dimension Y:" + results.deviceCapabilities?.screenDimensionY;
          this.openPopup("Terminal Details", terminal_details_response);
        }
        else {
          this.openPopup("Error", "Read Failed");
        }
      });
    }
  }

  display() {
    //Show text on the display
    if (this.session_key && this.hsn && this.display_text) {
      this.deviceService.display({
        deviceSession: this.session_key,
        hsn: this.hsn,
        text: this.display_text
      }).subscribe((results) => {
        if (!results) {
          this.openPopup("Error", "Display Failed");
        }
      });
    }
    else {
      if (!this.display_text) {
        this.openPopup("Error", "Please enter text to display");
      }
    }
  }

  clearDisplay() {
    //Clear display
    if (this.session_key && this.hsn) {
      this.deviceService.clearDisplay({
        deviceSession: this.session_key,
        hsn: this.hsn
      }).subscribe((results) => {
        if (!results) {
          this.openPopup("Error", "Clear Display Failed");
        }
      });
    }
  }

  readCard() {
    //Read the card
    if (this.session_key && this.hsn && this.amount) {
      this.device_Read_Card.hsn = this.hsn;
      this.device_Read_Card.amount = this.amount * 100;
      this.device_Read_Card.beep = this.beep;
      this.device_Read_Card.confirmAmount = this.confirmAmount;
      this.device_Read_Card.deviceSession = this.session_key;
      this.isWaiting = true;
      this.deviceService.readCard(this.device_Read_Card).subscribe((results) => {
        this.isWaiting = false;
        if (results) {
          var read_card_response = "";
          read_card_response += "Name:" + results.name + "<br\>";
          read_card_response += "Expiry:" + results.expiry + "<br\>";
          read_card_response += "Token:" + results.token + "<br\>";
          read_card_response += "Single Use Token:" + results.singleusetoken;
          this.openPopup("Card Read", read_card_response);
        }
        else {
          this.openPopup("Error", "Read Failed");
        }
      });
    }
    else {
      if (!this.amount) {
        this.openPopup("Error", "Please enter amount to charge");
      }
    }
  }

  readConfirmation() {
    //Read confirmation from device
    if (this.session_key && this.hsn && this.prompt) {
      this.isWaiting = true;
      this.deviceService.readConfirmation({
        deviceSession: this.session_key,
        hsn: this.hsn,
        prompt: this.prompt,
        beep: this.beep
      }).subscribe((results) => {
        this.isWaiting = false;
        if (results) {
          var read_confirmation_response = "";
          read_confirmation_response += "Confirmed:" + results.confirmed;
          this.openPopup("Confirmation", read_confirmation_response);
        }
        else {
          this.openPopup("Error", "Read Failed");
        }
      });
    }
    else {
      if (!this.prompt) {
        this.openPopup("Error", "Please enter amount to charge");
      }
    }
  }

  readInput() {
    //Read input from device
    if (this.session_key && this.hsn && this.prompt) {
      this.isWaiting = true;
      this.deviceService.readInput({
        deviceSession: this.session_key,
        hsn: this.hsn,
        prompt: this.prompt,
        beep: this.beep,
        format: this._format
      }).subscribe((results) => {
        this.isWaiting = false;
        if (results) {
          var read_input_response = results.input;
          this.openPopup("Read Input", read_input_response || '');
        }
        else {
          this.openPopup("Error", "Read Failed");
        }
      });
    }
    if (!this.prompt) {
      this.openPopup("Error", "Please enter a prompt");
    }
  }

  readManual() {
    //Read the card manually
    if (this.session_key && this.hsn) {
      this.device_Read_Manual.hsn = this.hsn;
      this.device_Read_Manual.amount = this.amount;
      this.device_Read_Manual.beep = this.beep;
      this.device_Read_Manual.deviceSession = this.session_key;
      this.isWaiting = true;
      this.deviceService.readManual(this.device_Read_Manual).subscribe((results) => {
        this.isWaiting = false;
        if (results) {
          var read_manual_response = "";
          read_manual_response += "Expiry:" + results.expiry + "<br\>";
          read_manual_response += "Token:" + results.token + "<br\>";
          this.openPopup("Read Input", read_manual_response);
        }
        else {
          this.openPopup("Error", "Please enter a prompt");
        }
      });
    }
  }
 
  cancel() {
    //Cancel the action
    if (this.session_key && this.hsn) {
      this.deviceService.cancel({
        deviceSession: this.session_key,
        hsn: this.hsn
      }).subscribe((results) => {
        this.isWaiting = !results;
        if (!results) {
          this.openPopup("Error", "Cancel Failed");
        }
      });
    }
  }

  public onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title: title, html: message }
    });
  }

}
