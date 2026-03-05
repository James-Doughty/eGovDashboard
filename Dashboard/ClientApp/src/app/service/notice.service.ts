// notice.service.ts
import { Injectable, NgModule } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: []
})
export class NoticeService {
  private updateNotice = new Subject<any>();

  updateParent(value: any) {
    this.updateNotice.next(value);
  }

  getUpdateNotice() {
    return this.updateNotice.asObservable();
  }
}
