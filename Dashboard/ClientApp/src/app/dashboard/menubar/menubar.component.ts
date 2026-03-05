import {   Component, Input } from '@angular/core';

import { UserNavigationBar_Model } from '../../Model/Base/UserNavigationBar_Model';
import { OrderByPipe } from '../../Pipe/OrderBy';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MenusModule } from '@progress/kendo-angular-menu';
import { UserPayloadService } from '../../service/UserPayload.service';
import { TransactionGridService } from '../../service/TransactionGrid.service';

interface MenuItem {
  text: string | null;
  url: string | null;
  items: MenuItem[];
  order: number | null;
}

@Component({
    selector: 'menubar',
    imports: [FormsModule, RouterModule, OrderByPipe, MenusModule, TransactionGridService],
    templateUrl: './menubar.component.html',
    styleUrls: ['./menubar.component.scss']
})
export class MenubarComponent {
  public _menubar: MenuItem[] = [];

  constructor(private route: Router, private userPayloadService: UserPayloadService,
    private transactionService: TransactionGridService) {
  }

  ngOnInit() {
    if (this.userPayloadService.menuBar.length > 0) {
      this._menubar = this.userPayloadService.menuBar;
    }
    else {
      this.userPayloadService.menuBarStatus$.subscribe((menubar) => {
        if (menubar) {
          this._menubar = menubar;
        }
      });
    }
  }

  routeUrl = (url: string) => {
    console.log('url', url);
    this.transactionService.cacheServiceClear();
    this.route.navigate([decodeURI(url)]);
  }
}
