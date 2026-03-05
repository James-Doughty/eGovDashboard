import { Component, Input } from '@angular/core';

import { GridMerchantTerminal_Model } from '../../../../Model/Base/GridMerchantTerminal_Model';
import { OrderByPipe } from '../../../../Pipe/OrderBy';

@Component({
    selector: 'merchant-terminal-tooltip-terminal',
    imports: [OrderByPipe],
    templateUrl: './tooltip-terminal.component.html',
    styleUrls: ['./tooltip-terminal.component.scss']
})
export class TooltipTerminalComponent {
  @Input() merchant: GridMerchantTerminal_Model | null = null;

  get terminals() {
    return this.merchant?.terminals;
  }
}
