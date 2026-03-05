import { Injectable, NgModule } from "@angular/core";
import { BehaviorSubject, Observable, of, throwError } from "rxjs";
import { catchError, switchMap } from "rxjs/operators";
import { UserAccess_Payload_Model } from "../Model/Base/UserAccess_Payload_Model";
import { User_Payload_WebApi } from "../WebApi/Base/User_Payload_WebApi";
import { tap } from 'rxjs';
import { Preference_Model } from "../Model/Base/Preference_Model";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";
import { UserNavigationBar_Model } from "../Model/Base/UserNavigationBar_Model";

interface MenuItem {
  text: string | null;
  url: string | null;
  items: MenuItem[];
  order: number | null;
}

@Injectable({
  providedIn: 'root'
})
  @NgModule({
  imports: [User_Payload_WebApi],
  providers: [User_Payload_WebApi]
})
export class UserPayloadService {
  private _userPayloadData: UserAccess_Payload_Model | null = null;
  private fetchedDataSubject = new BehaviorSubject<UserAccess_Payload_Model | undefined>(undefined);
  private dataFetched = false;
  private fetchInProgress = false; // Flag to check if a fetch is in progress
  private fetchSubject = new BehaviorSubject<boolean>(false);

  public get userPayloadData() {
    return this._userPayloadData;
  }

  public get fetched() {
    return this.dataFetched;  
  }

  menuBarStatus$ = new BehaviorSubject<MenuItem[] | undefined>(undefined);

  constructor(private user_payload_webapi: User_Payload_WebApi) {
    console.log('fetching constructor', this.fetchInProgress);
  }

  public get_User(allowCached?: boolean): Observable<UserAccess_Payload_Model> {
    if (typeof allowCached === 'undefined') {
      allowCached = true;
    }
    if (!allowCached) {
      this.dataFetched = false;
    }
    
    if (this.dataFetched && allowCached && this._userPayloadData) {
      return of(this._userPayloadData as UserAccess_Payload_Model);
    } else {
      if (!this.fetchInProgress) {
        this.fetchInProgress = true;
        this.fetchSubject.next(true);

        return this.user_payload_webapi.GetUser().pipe(
          catchError((error: any) => {
            console.error('Error fetching data:', error);
            this.fetchInProgress = false;
            return throwError(error);
          }),
          switchMap((user_Payload: UserAccess_Payload_Model | null) => {
            console.log('gotcha');
            if (user_Payload) {
              console.log('gotcha data');
              this._userPayloadData = user_Payload;
              this._menuBar = this.menuBarInitiate(null);
              this.menuBarStatus$.next(this._menuBar);
              this.menuBarStatus$.complete();
              console.log('this._menuBar', this._menuBar);
              this.fetchedDataSubject.next(user_Payload);
              this.dataFetched = true;
              this.fetchInProgress = false;
              this.fetchSubject.next(false);
              return of(user_Payload);
            } else {
              console.log('gotcha no data');
              this.fetchInProgress = false;
              this.fetchSubject.next(false);
              return throwError("Error fetching data: User payload is null.");
            }
          })
        );
      } else {
        return this.fetchSubject.pipe(
          switchMap((fetchInProgress) => {
            if (fetchInProgress) {
              return this.fetchSubject.pipe(
                switchMap((fetchInProgress) => this.get_User(allowCached))
              );
            } else {
              return of(this._userPayloadData as UserAccess_Payload_Model);
            }
          })
        );
      }
    }
  }

  public save(userNavigationBar: UserNavigationBar_Model): Observable<Action_Result_Model> {
    return this.user_payload_webapi.Save(userNavigationBar).pipe(
      tap(us => {
        if (us.valid) {
          this._userPayloadData = us.object;
        }
        return us;
      })
    );
  }

  public get menuBar() {
    return this._menuBar;
  }

  private _menuBar: MenuItem[] = [];

  private menuBarInitiate(parent_Id: number | null | undefined): MenuItem[] {
    const items: MenuItem[] = [];

    if (this._userPayloadData?.navigationBar) {
      const filteredItems = this._userPayloadData?.navigationBar
        .filter((item) => item.parent_Id === parent_Id)
        .map((item) => ({
          text: item.friendly_Name || '',
          url: item.url || null,
          items: this.menuBarInitiate(item.id),
          order: item.order || null,
        }));

      const sortedItems = filteredItems ? filteredItems.sort((a, b) => (a.order || 0) - (b.order || 0)) : [];

      if (sortedItems) {
        items.push(...sortedItems);
      }
    }

    return items;
  }
}
